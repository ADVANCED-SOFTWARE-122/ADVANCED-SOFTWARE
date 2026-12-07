using Qaryati.Domain.Jobs;

namespace Qaryati.Application.Jobs;

public interface IBackgroundJobExecutor
{
    Task ExecuteAsync(BackgroundJob job, IJobProgressReporter progressReporter, CancellationToken cancellationToken = default);
}
