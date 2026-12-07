
using Qaryati.Contracts.DTO.Responses.VillageGraph;

namespace Qaryati.Application.VillageGraph.Strategies;

public sealed class DfsTraversalStrategy : IGraphTraversalStrategy
{
    public string Key => "dfs";

    public GraphTraversalResponse Execute(VillageGraph graph, int startId, int maxDepth, CancellationToken ct)
    {
        var visited = new HashSet<int>();
        var stack = new Stack<(int Id, int Depth)>();
        var nodes = new List<GraphNodeResponse>();
        stack.Push((startId, 0));
        while (stack.Count > 0)
        {
            ct.ThrowIfCancellationRequested();
            var (id, depth) = stack.Pop();
            if (!visited.Add(id)) continue;
            nodes.Add(new GraphNodeResponse(id, graph.Names[id], depth));
            if (depth == maxDepth) continue;
            var neighbors = graph.Outgoing[id];

            for (var i = neighbors.Length - 1; i >= 0; i--)
                if (!visited.Contains(neighbors[i]))
                    stack.Push((neighbors[i], depth + 1));
        }

        return new GraphTraversalResponse(startId, Key, maxDepth, nodes);
    }
}
