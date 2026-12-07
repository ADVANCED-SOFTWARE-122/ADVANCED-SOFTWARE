
using Qaryati.Contracts.DTO.Responses.VillageGraph;

namespace Qaryati.Application.VillageGraph.Strategies;

public sealed class BfsTraversalStrategy : IGraphTraversalStrategy
{
    public string Key => "bfs";

    public GraphTraversalResponse Execute(VillageGraph graph, int startId, int maxDepth, CancellationToken ct)
    {
        var visited = new HashSet<int> { startId };
        var queue = new Queue<(int Id, int Depth)>();
        var nodes = new List<GraphNodeResponse>();

        queue.Enqueue((startId, 0));

        while (queue.Count > 0)
        {
            ct.ThrowIfCancellationRequested();
            var (id, depth) = queue.Dequeue();
            nodes.Add(new GraphNodeResponse(id, graph.Names[id], depth));
            if (depth == maxDepth) continue;
            foreach (var next in graph.Outgoing[id])
                if (visited.Add(next)) queue.Enqueue((next, depth + 1));
        }

        return new GraphTraversalResponse(startId, Key, maxDepth, nodes);
    }
}
