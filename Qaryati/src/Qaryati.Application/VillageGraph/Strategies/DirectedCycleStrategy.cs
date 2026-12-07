
using Qaryati.Contracts.DTO.Responses.VillageGraph;

namespace Qaryati.Application.VillageGraph.Strategies;

public sealed class DirectedCycleStrategy : IGraphCycleStrategy
{
    public GraphCycleResponse Execute(VillageGraph graph, CancellationToken ct)
    {
        var state = new Dictionary<int, int>();
        var active = new List<int>();
        var position = new Dictionary<int, int>();
        foreach (var root in graph.Names.Keys.Order())
        {
            if (state.ContainsKey(root)) continue;
            var stack = new Stack<(int Id, int Index)>();
            stack.Push((root, 0));
            state[root] = 1;
            position[root] = active.Count;
            active.Add(root);
            while (stack.Count > 0)
            {
                ct.ThrowIfCancellationRequested();
                var (id, index) = stack.Pop();
                var neighbors = graph.Outgoing[id];
                if (index == neighbors.Length)
                {
                    state[id] = 2;
                    position.Remove(id);
                    active.RemoveAt(active.Count - 1);
                    continue;
                }

                stack.Push((id, index + 1));
                var next = neighbors[index];
                if (state.GetValueOrDefault(next) == 1)
                {
                    return new GraphCycleResponse(true, active.Skip(position[next]).Append(next).ToArray());
                }

                if (state.ContainsKey(next)) continue;
                state[next] = 1;
                position[next] = active.Count;
                active.Add(next);
                stack.Push((next, 0));
            }
        }
        return new GraphCycleResponse(false, []);
    }
}
