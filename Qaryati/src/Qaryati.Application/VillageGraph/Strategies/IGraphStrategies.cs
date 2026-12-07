
using Qaryati.Contracts.DTO.Responses.VillageGraph;

namespace Qaryati.Application.VillageGraph.Strategies;

public interface IGraphTraversalStrategy
{
    string Key { get; }
    GraphTraversalResponse Execute(VillageGraph graph, int startId, int maxDepth, CancellationToken ct);
}

public interface IGraphComponentStrategy
{
    string Key { get; }
    IReadOnlyList<IReadOnlyList<int>> Execute(VillageGraph graph, CancellationToken ct);
}

public interface IGraphPathStrategy
{
    GraphPathResponse Execute(VillageGraph graph, int sourceId, int targetId, CancellationToken ct);
}

public interface IGraphCycleStrategy
{
    GraphCycleResponse Execute(VillageGraph graph, CancellationToken ct);
}
