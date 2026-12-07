using Qaryati.Application.Jobs;
using Qaryati.Contracts.DTO.Responses.Jobs;

namespace Qaryati.Application.Services.Interfaces;

public interface IBackgroundJobService
{
    Task<JobAcceptedResponse> EnqueueAsync(EnqueueJobRequest request, CancellationToken cancellationToken = default);
    Task<JobStatusResponse> GetStatusAsync(Guid jobId, Guid ownerId, CancellationToken cancellationToken = default);
}
