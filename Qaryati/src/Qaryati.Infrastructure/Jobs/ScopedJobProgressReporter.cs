using Microsoft.Extensions.DependencyInjection;
using Qaryati.Application.Jobs;
using Qaryati.Application.Repositories.Interfaces;

namespace Qaryati.Infrastructure.Jobs;

public class ScopedJobProgressReporter : IJobProgressReporter
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly Guid _jobId;
    private readonly Guid _leaseToken;
    private int _lastProgress;

    public ScopedJobProgressReporter(IServiceScopeFactory scopeFactory, Guid jobId, Guid leaseToken)
    {
        _scopeFactory = scopeFactory;
        _jobId = jobId;
        _leaseToken = leaseToken;
    }

    public async Task ReportAsync(int progress, CancellationToken cancellationToken = default)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IBackgroundJobRepository>();
        var reporter = new JobProgressReporter(repository, _jobId, _leaseToken);
        if (progress < _lastProgress)
            throw new ArgumentException("Job progress cannot decrease.", nameof(progress));

        await reporter.ReportAsync(progress, cancellationToken);
        _lastProgress = progress;
    }
}
