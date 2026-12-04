using Microsoft.EntityFrameworkCore;
using Npgsql;
using Qaryati.Application.Jobs;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Domain.Enums;
using Qaryati.Domain.Jobs;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories.Classes;

public class BackgroundJobRepository : IBackgroundJobRepository
{
    private readonly QaryatiDbContext _context;

    public BackgroundJobRepository(QaryatiDbContext context)
    {
        _context = context;
    }

    public async Task<JobEnqueueResult> EnqueueAsync(BackgroundJob job, CancellationToken cancellationToken = default)
    {
        var existing = await _context.BackgroundJobs.AsNoTracking().FirstOrDefaultAsync(x => x.OwnerId == job.OwnerId && x.IdempotencyKey == job.IdempotencyKey, cancellationToken);

        if (existing is not null)
            return new JobEnqueueResult(existing, true);

        _context.BackgroundJobs.Add(job);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return new JobEnqueueResult(job, false);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException postgresException && postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            _context.Entry(job).State = EntityState.Detached;
            existing = await _context.BackgroundJobs.AsNoTracking().FirstOrDefaultAsync(x => x.OwnerId == job.OwnerId && x.IdempotencyKey == job.IdempotencyKey, cancellationToken);

            if (existing is null)
                throw;
            return new JobEnqueueResult(existing, true);
        }
    }

    public async Task<BackgroundJob?> GetByIdAsync(Guid jobId, Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await _context.BackgroundJobs.AsNoTracking().Where(x => x.Id == jobId && x.OwnerId == ownerId).Select(x => new BackgroundJob
        {
            Id = x.Id,
            OwnerId = x.OwnerId,
            Type = x.Type,
            Status = x.Status,
            Progress = x.Progress,
            AttemptCount = x.AttemptCount,
            MaxAttempts = x.MaxAttempts,
            Result = x.Result,
            ErrorMessage = x.ErrorMessage,
            CreatedAtUtc = x.CreatedAtUtc,
            UpdatedAtUtc = x.UpdatedAtUtc,
            StartedAtUtc = x.StartedAtUtc,
            CompletedAtUtc = x.CompletedAtUtc,
            NextAttemptAtUtc = x.NextAttemptAtUtc
        }).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<BackgroundJob?> ClaimNextAsync(DateTime nowUtc, TimeSpan leaseDuration, CancellationToken cancellationToken = default)
    {
        var leaseToken = Guid.NewGuid();
        var leaseExpiresAtUtc = nowUtc.Add(leaseDuration);
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        var jobs = await _context.BackgroundJobs.FromSqlInterpolated($"""
            SELECT *
            FROM "BackgroundJobs"
            WHERE "Status" IN ({(int)BackgroundJobStatus.Pending}, {(int)BackgroundJobStatus.RetryScheduled})
              AND "NextAttemptAtUtc" <= {nowUtc}
              AND "AttemptCount" < "MaxAttempts"
            ORDER BY "NextAttemptAtUtc", "CreatedAtUtc", "Id"
            LIMIT 1
            FOR UPDATE SKIP LOCKED
            """).ToListAsync(cancellationToken);
        var job = jobs.FirstOrDefault();
        if (job is null)
        {
            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        job.Status = BackgroundJobStatus.Processing;
        job.AttemptCount++;
        job.Progress = 0;
        job.StartedAtUtc ??= nowUtc;
        job.UpdatedAtUtc = nowUtc;
        job.LeaseToken = leaseToken;
        job.LeaseExpiresAtUtc = leaseExpiresAtUtc;
        job.ErrorMessage = null;
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        _context.Entry(job).State = EntityState.Detached;
        return job;
    }
    private IQueryable<BackgroundJob> GetActiveJob(Guid jobId, Guid leaseToken, DateTime nowUtc)
    {
        return _context.BackgroundJobs.Where(x => x.Id == jobId && x.Status == BackgroundJobStatus.Processing && x.LeaseToken == leaseToken && x.LeaseExpiresAtUtc > nowUtc);
    }
    public async Task<bool> RenewLeaseAsync(Guid jobId, Guid leaseToken, DateTime nowUtc, DateTime leaseExpiresAtUtc, CancellationToken cancellationToken = default)
    {
        var affected = await GetActiveJob(jobId, leaseToken, nowUtc).Where(x => x.LeaseExpiresAtUtc < leaseExpiresAtUtc).ExecuteUpdateAsync(setters => setters
            .SetProperty(x => x.LeaseExpiresAtUtc, leaseExpiresAtUtc)
            .SetProperty(x => x.UpdatedAtUtc, nowUtc), cancellationToken);
        return affected == 1;
    }

    public async Task<bool> UpdateProgressAsync(Guid jobId, Guid leaseToken, int progress, DateTime nowUtc, CancellationToken cancellationToken = default)
    {
        if (progress < 0 || progress > 99)
            throw new ArgumentOutOfRangeException(nameof(progress));
        var affected = await GetActiveJob(jobId, leaseToken, nowUtc).Where(x => x.Progress <= progress).ExecuteUpdateAsync(setters => setters
            .SetProperty(x => x.Progress, progress)
            .SetProperty(x => x.UpdatedAtUtc, nowUtc), cancellationToken);
        return affected == 1;
    }

    public async Task<bool> CompleteAsync(Guid jobId, Guid leaseToken, string result, DateTime nowUtc, CancellationToken cancellationToken = default)
    {
        var affected = await GetActiveJob(jobId, leaseToken, nowUtc).ExecuteUpdateAsync(setters => setters
            .SetProperty(x => x.Status, BackgroundJobStatus.Completed)
            .SetProperty(x => x.Progress, 100)
            .SetProperty(x => x.Result, result)
            .SetProperty(x => x.ErrorMessage, (string?)null)
            .SetProperty(x => x.CompletedAtUtc, nowUtc)
            .SetProperty(x => x.UpdatedAtUtc, nowUtc)
            .SetProperty(x => x.LeaseToken, (Guid?)null)
            .SetProperty(x => x.LeaseExpiresAtUtc, (DateTime?)null)
            .SetProperty(x => x.FileContent, (byte[]?)null), cancellationToken);
        return affected == 1;
    }

    public async Task<bool> ScheduleRetryAsync(Guid jobId, Guid leaseToken, string errorMessage, DateTime nextAttemptAtUtc, DateTime nowUtc, CancellationToken cancellationToken = default)
    {
        var affected = await GetActiveJob(jobId, leaseToken, nowUtc).Where(x => x.AttemptCount < x.MaxAttempts).ExecuteUpdateAsync(setters => setters
            .SetProperty(x => x.Status, BackgroundJobStatus.RetryScheduled)
            .SetProperty(x => x.ErrorMessage, errorMessage)
            .SetProperty(x => x.NextAttemptAtUtc, nextAttemptAtUtc)
            .SetProperty(x => x.UpdatedAtUtc, nowUtc)
            .SetProperty(x => x.LeaseToken, (Guid?)null)
            .SetProperty(x => x.LeaseExpiresAtUtc, (DateTime?)null), cancellationToken);
        return affected == 1;
    }

    public async Task<bool> MoveToDeadLetterAsync(Guid jobId, Guid leaseToken, string errorMessage, DateTime nowUtc, CancellationToken cancellationToken = default)
    {
        var affected = await GetActiveJob(jobId, leaseToken, nowUtc).ExecuteUpdateAsync(setters => setters
            .SetProperty(x => x.Status, BackgroundJobStatus.DeadLettered)
            .SetProperty(x => x.ErrorMessage, errorMessage)
            .SetProperty(x => x.CompletedAtUtc, nowUtc)
            .SetProperty(x => x.UpdatedAtUtc, nowUtc)
            .SetProperty(x => x.LeaseToken, (Guid?)null)
            .SetProperty(x => x.LeaseExpiresAtUtc, (DateTime?)null)
            .SetProperty(x => x.FileContent, (byte[]?)null), cancellationToken);
        return affected == 1;
    }
    public async Task<int> RecoverExpiredJobsAsync(DateTime nowUtc, CancellationToken cancellationToken = default)
    {
        var expired = _context.BackgroundJobs.Where(x => x.Status == BackgroundJobStatus.Processing && x.LeaseExpiresAtUtc <= nowUtc);
        var deadLettered = await expired.Where(x => x.AttemptCount >= x.MaxAttempts).ExecuteUpdateAsync(setters => setters
            .SetProperty(x => x.Status, BackgroundJobStatus.DeadLettered)
            .SetProperty(x => x.ErrorMessage, "Job execution lease expired and maximum attempts were reached.")
            .SetProperty(x => x.CompletedAtUtc, nowUtc)
            .SetProperty(x => x.UpdatedAtUtc, nowUtc)
            .SetProperty(x => x.LeaseToken, (Guid?)null)
            .SetProperty(x => x.LeaseExpiresAtUtc, (DateTime?)null)
            .SetProperty(x => x.FileContent, (byte[]?)null), cancellationToken);
        var retried = await expired.Where(x => x.AttemptCount < x.MaxAttempts).ExecuteUpdateAsync(setters => setters
            .SetProperty(x => x.Status, BackgroundJobStatus.RetryScheduled)
            .SetProperty(x => x.ErrorMessage, "Job execution lease expired.")
            .SetProperty(x => x.NextAttemptAtUtc, x => x.AttemptCount == 1 ? nowUtc.AddSeconds(10) : nowUtc.AddSeconds(20))
            .SetProperty(x => x.UpdatedAtUtc, nowUtc)
            .SetProperty(x => x.LeaseToken, (Guid?)null)
            .SetProperty(x => x.LeaseExpiresAtUtc, (DateTime?)null), cancellationToken);
        return deadLettered + retried;
    }
}
