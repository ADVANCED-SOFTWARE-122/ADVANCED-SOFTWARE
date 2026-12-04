using Qaryati.Domain.Jobs;

namespace Qaryati.Application.Jobs;

public sealed record JobEnqueueResult(BackgroundJob Job, bool IsExistingJob);
