using Qaryati.Application.Jobs;
using Qaryati.Domain.Jobs;

namespace Qaryati.Application.Repositories.Interfaces;

public interface IBackgroundJobRepository
{
    Task<JobEnqueueResult> EnqueueAsync(BackgroundJob job, CancellationToken cancellationToken = default);
    Task<BackgroundJob?> GetByIdAsync(Guid jobId, Guid ownerId, CancellationToken cancellationToken = default);
    Task<BackgroundJob?> ClaimNextAsync(DateTime nowUtc, TimeSpan leaseDuration, CancellationToken cancellationToken = default);
    Task<bool> RenewLeaseAsync(Guid jobId, Guid leaseToken, DateTime nowUtc, DateTime leaseExpiresAtUtc, CancellationToken cancellationToken = default);
    Task<bool> UpdateProgressAsync(Guid jobId, Guid leaseToken, int progress, DateTime nowUtc, CancellationToken cancellationToken = default);
    Task<bool> CompleteAsync(Guid jobId, Guid leaseToken, string result, DateTime nowUtc, CancellationToken cancellationToken = default);
    Task<bool> ScheduleRetryAsync(Guid jobId, Guid leaseToken, string errorMessage, DateTime nextAttemptAtUtc, DateTime nowUtc, CancellationToken cancellationToken = default);
    Task<bool> MoveToDeadLetterAsync(Guid jobId, Guid leaseToken, string errorMessage, DateTime nowUtc, CancellationToken cancellationToken = default);
    Task<int> RecoverExpiredJobsAsync(DateTime nowUtc, CancellationToken cancellationToken = default);
}
