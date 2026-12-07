
namespace Qaryati.Application.VillageGraph.Strategies;

public sealed class WeakComponentsStrategy : IGraphComponentStrategy
{
    public string Key => "weak";

    public IReadOnlyList<IReadOnlyList<int>> Execute(VillageGraph graph, CancellationToken ct)
    {
        var visited = new HashSet<int>();
        var result = new List<IReadOnlyList<int>>();
        foreach (var root in graph.Names.Keys.Order())
        {
            ct.ThrowIfCancellationRequested();
            if (!visited.Add(root)) continue;
            var component = new List<int>();
            var queue = new Queue<int>();
            queue.Enqueue(root);
            while (queue.Count > 0)
            {
                ct.ThrowIfCancellationRequested();
                var id = queue.Dequeue();
                component.Add(id);
                foreach (var next in graph.Outgoing[id].Concat(graph.Incoming[id]).Distinct().Order())
                {
                    if (visited.Add(next)) queue.Enqueue(next);
                }
            }

            component.Sort();
            result.Add(component);
        }

        return result.OrderByDescending(x => x.Count).ThenBy(x => x[0]).ToArray();
    }
}
