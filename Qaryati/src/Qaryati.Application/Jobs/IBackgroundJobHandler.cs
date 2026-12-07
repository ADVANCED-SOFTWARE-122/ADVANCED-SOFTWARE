using Qaryati.Domain.Enums;
using Qaryati.Domain.Jobs;

namespace Qaryati.Application.Jobs;

public interface IBackgroundJobHandler
{
    BackgroundJobType Type { get; }
    Task<string> ExecuteAsync(BackgroundJob job, IJobProgressReporter progressReporter, CancellationToken cancellationToken = default);
}
