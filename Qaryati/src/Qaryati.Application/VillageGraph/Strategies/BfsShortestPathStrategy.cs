
using Qaryati.Contracts.DTO.Responses.VillageGraph;

namespace Qaryati.Application.VillageGraph.Strategies;

public sealed class BfsShortestPathStrategy : IGraphPathStrategy
{
    public GraphPathResponse Execute(VillageGraph graph, int sourceId, int targetId, CancellationToken ct)
    {
        var parents = new Dictionary<int, int?> { [sourceId] = null };
        var queue = new Queue<int>();
        queue.Enqueue(sourceId);

        while (queue.Count > 0 && !parents.ContainsKey(targetId))
        {
            ct.ThrowIfCancellationRequested();
            var id = queue.Dequeue();
            foreach (var next in graph.Outgoing[id])
            {
                if (parents.ContainsKey(next)) continue;
                parents[next] = id;
                queue.Enqueue(next);
            }
        }

        if (!parents.ContainsKey(targetId)) return new GraphPathResponse(sourceId, targetId, false, -1, []);
        var ids = new List<int>();

        for (int? id = targetId; id.HasValue; id = parents[id.Value])
            ids.Add(id.Value);
        ids.Reverse();

        return new GraphPathResponse(sourceId, targetId, true, ids.Count - 1, ids.Select((id, depth) => new GraphNodeResponse(id, graph.Names[id], depth)).ToArray());
    }
}
