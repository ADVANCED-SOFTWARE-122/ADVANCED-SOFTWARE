
namespace Qaryati.Application.VillageGraph.Strategies;

public sealed class StrongComponentsStrategy : IGraphComponentStrategy
{
    public string Key => "strong";

    public IReadOnlyList<IReadOnlyList<int>> Execute(VillageGraph graph, CancellationToken ct)
    {
        var visited = new HashSet<int>();
        var order = new List<int>();
        foreach (var root in graph.Names.Keys.Order())
        {
            if (!visited.Add(root)) continue;
            var stack = new Stack<(int Id, int Index)>();
            stack.Push((root, 0));
            while (stack.Count > 0)
            {
                ct.ThrowIfCancellationRequested();
                var (id, index) = stack.Pop();
                var neighbors = graph.Outgoing[id];
                if (index == neighbors.Length)
                {
                    order.Add(id);
                    continue;
                }

                stack.Push((id, index + 1));
                if (visited.Add(neighbors[index]))
                    stack.Push((neighbors[index], 0));
            }
        }

        var assigned = new HashSet<int>();
        var result = new List<IReadOnlyList<int>>();

        for (var i = order.Count - 1; i >= 0; i--)
        {
            ct.ThrowIfCancellationRequested();
            var root = order[i];
            if (!assigned.Add(root)) continue;
            var component = new List<int>();
            var stack = new Stack<int>();
            stack.Push(root);

            while (stack.Count > 0)
            {
                ct.ThrowIfCancellationRequested();
                var id = stack.Pop();
                component.Add(id);
                foreach (var next in graph.Incoming[id])
                    if (assigned.Add(next))
                        stack.Push(next);
            }

            component.Sort();
            result.Add(component);
        }

        return result.OrderByDescending(x => x.Count).ThenBy(x => x[0]).ToArray();
    }
}
