using Microsoft.EntityFrameworkCore;
using Npgsql;
using Qaryati.Application.Jobs;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Domain.Enums;
using Qaryati.Domain.Jobs;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Jobs;

public class BackgroundJobExecutor : IBackgroundJobExecutor
{
    private readonly QaryatiDbContext _context;
    private readonly IBackgroundJobRepository _repository;
    private readonly IEnumerable<IBackgroundJobHandler> _handlers;

    public BackgroundJobExecutor(QaryatiDbContext context, IBackgroundJobRepository repository, IEnumerable<IBackgroundJobHandler> handlers)
    {
        _context = context;
        _repository = repository;
        _handlers = handlers;
    }

    public async Task ExecuteAsync(BackgroundJob job, IJobProgressReporter progressReporter, CancellationToken cancellationToken = default)
    {
        if (!job.LeaseToken.HasValue)
            throw new JobLeaseLostException();

        var handler = _handlers.SingleOrDefault(x => x.Type == job.Type) ?? throw new PermanentJobException("No handler is registered for this job type.");

        try
        {
            if (job.Type == BackgroundJobType.BulkImport)
            {
                await ExecuteTransactionalAsync(job, handler, progressReporter, cancellationToken);
            }
            else
            {
                await ExecuteStandardAsync(job, handler, progressReporter, cancellationToken);
            }
        }
        catch (NpgsqlException exception) when (exception.IsTransient)
        {
            throw new TransientJobException("A temporary database error occurred.", exception);
        }
        catch (DbUpdateException exception) when (exception.InnerException is NpgsqlException databaseException && databaseException.IsTransient)
        {
            throw new TransientJobException("A temporary database update error occurred.", exception);
        }
    }

    private async Task ExecuteTransactionalAsync(BackgroundJob job, IBackgroundJobHandler handler, IJobProgressReporter progressReporter, CancellationToken cancellationToken)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        var result = await handler.ExecuteAsync(job, progressReporter, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        var completed = await _repository.CompleteAsync(job.Id, job.LeaseToken!.Value, result, DateTime.UtcNow, cancellationToken);

        if (!completed)
            throw new JobLeaseLostException();

        await transaction.CommitAsync(cancellationToken);
    }

    private async Task ExecuteStandardAsync(BackgroundJob job, IBackgroundJobHandler handler, IJobProgressReporter progressReporter, CancellationToken cancellationToken)
    {
        var result = await handler.ExecuteAsync(job, progressReporter, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        var completed = await _repository.CompleteAsync(job.Id, job.LeaseToken!.Value, result, DateTime.UtcNow, cancellationToken);

        if (!completed)
            throw new JobLeaseLostException();
    }
}
