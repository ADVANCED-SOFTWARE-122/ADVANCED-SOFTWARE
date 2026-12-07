
using Qaryati.Application.VillageGraph.Strategies;
using Qaryati.Contracts.DTO.Responses.VillageGraph;

namespace Qaryati.Application.VillageGraph;

public sealed class VillageGraphService(IVillageGraphRepository repository, IEnumerable<IGraphTraversalStrategy> traversals, IEnumerable<IGraphComponentStrategy> components, IGraphPathStrategy pathStrategy, IGraphCycleStrategy cycleStrategy) : IVillageGraphService
{
    private readonly Dictionary<string, IGraphTraversalStrategy> _traversals =
        traversals.ToDictionary(x => x.Key, StringComparer.OrdinalIgnoreCase);

    private readonly Dictionary<string, IGraphComponentStrategy> _components =
        components.ToDictionary(x => x.Key, StringComparer.OrdinalIgnoreCase);

    public async Task<GraphTraversalResponse> TraverseAsync(
        int villageId, string strategy, int maxDepth, CancellationToken ct = default)
    {
        if (maxDepth is < 0 or > 15)
            throw new InvalidGraphQueryException("maxDepth must be between 0 and 15.");

        if (string.IsNullOrWhiteSpace(strategy) ||
            !_traversals.TryGetValue(strategy, out var algorithm))
            throw new InvalidGraphQueryException("Strategy must be bfs or dfs.");

        var graph = await LoadAsync(ct);
        graph.RequireVillage(villageId);

        return algorithm.Execute(graph, villageId, maxDepth, ct);
    }

    public async Task<GraphPathResponse> ShortestPathAsync(
        int sourceId, int targetId, CancellationToken ct = default)
    {
        var graph = await LoadAsync(ct);
        graph.RequireVillage(sourceId);
        graph.RequireVillage(targetId);

        return pathStrategy.Execute(graph, sourceId, targetId, ct);
    }

    public async Task<GraphComponentsResponse> ComponentsAsync(
        string mode, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(mode) ||
            !_components.TryGetValue(mode, out var algorithm))
            throw new InvalidGraphQueryException("Mode must be weak or strong.");

        var graph = await LoadAsync(ct);
        var groups = algorithm.Execute(graph, ct);

        var result = groups.Select((ids, index) =>
            new GraphComponentResponse(index + 1, ids.Count, ids)).ToArray();

        return new GraphComponentsResponse(
            algorithm.Key, result.Length, result);
    }

    public async Task<GraphCycleResponse> FindCycleAsync(
        CancellationToken ct = default)
    {
        return cycleStrategy.Execute(await LoadAsync(ct), ct);
    }

    private async Task<VillageGraph> LoadAsync(CancellationToken ct)
    {
        return new VillageGraph(await repository.GetSnapshotAsync(ct));
    }
}
