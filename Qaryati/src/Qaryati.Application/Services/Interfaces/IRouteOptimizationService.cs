
using Qaryati.Contracts.DTO.Requests.Routes;
using Qaryati.Contracts.DTO.Responses.Routes;

namespace Qaryati.Application.Routes;

public interface IRouteOptimizationService
{
    Task<OptimizeVillageRouteResponse> OptimizeAsync(OptimizeVillageRouteRequest request, CancellationToken ct = default);
}
