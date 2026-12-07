
namespace Qaryati.Application.Routes.Strategies;

public sealed class NearestNeighborRouteStrategy : IRouteOrderingStrategy
{
    public string Key => "nearest-neighbor";
    public int[] Optimize(RouteCostMatrix matrix, int startIndex, bool returnToStart, CancellationToken ct)
    {
        var remaining = Enumerable.Range(0, matrix.Count).Where(x => x != startIndex).ToHashSet();
        var route = new List<int> { startIndex };
        while (remaining.Count > 0)
        {
            ct.ThrowIfCancellationRequested();
            var current = route[^1];
            var nearest = remaining.OrderBy(x => matrix[current, x].DistanceKm).ThenBy(x => x).First();
            route.Add(nearest);
            remaining.Remove(nearest);
        }
        return route.ToArray();
    }
}
