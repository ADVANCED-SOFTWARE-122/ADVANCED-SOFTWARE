using Qaryati.Application.Repositories.Interfaces;

namespace Qaryati.Application.Jobs;

public class JobProgressReporter : IJobProgressReporter
{
    private readonly IBackgroundJobRepository _repository;
    private readonly Guid _jobId;
    private readonly Guid _leaseToken;
    private int _lastProgress;

    public JobProgressReporter(IBackgroundJobRepository repository, Guid jobId, Guid leaseToken)
    {
        _repository = repository;
        _jobId = jobId;
        _leaseToken = leaseToken;
    }

    public async Task ReportAsync(int progress, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (progress < 0 || progress > 99)
            throw new ArgumentOutOfRangeException(nameof(progress));
        if (progress < _lastProgress)
            throw new ArgumentException("Job progress cannot decrease.", nameof(progress));
        var updated = await _repository.UpdateProgressAsync(_jobId, _leaseToken, progress, DateTime.UtcNow, cancellationToken);
        if (!updated)
            throw new JobLeaseLostException();
        _lastProgress = progress;
    }
}
