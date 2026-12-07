using Qaryati.Contracts.DTO.Responses.Heritage;

namespace Qaryati.Application.Services.Interfaces;

public interface IHeritagePriorityService
{
    Task<HeritagePriorityReportResponse> GetPrioritiesAsync(CancellationToken cancellationToken = default);
}
