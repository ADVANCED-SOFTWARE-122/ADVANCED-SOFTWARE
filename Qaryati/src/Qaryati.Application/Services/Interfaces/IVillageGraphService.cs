
using Qaryati.Contracts.DTO.Responses.VillageGraph;

namespace Qaryati.Application.VillageGraph;

public interface IVillageGraphService
{
    Task<GraphTraversalResponse> TraverseAsync(int villageId, string strategy, int maxDepth, CancellationToken ct = default);
    Task<GraphPathResponse> ShortestPathAsync(int sourceId, int targetId, CancellationToken ct = default);
    Task<GraphComponentsResponse> ComponentsAsync(string mode, CancellationToken ct = default);
    Task<GraphCycleResponse> FindCycleAsync(CancellationToken ct = default);
}
