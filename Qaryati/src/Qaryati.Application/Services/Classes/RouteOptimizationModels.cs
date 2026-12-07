
namespace Qaryati.Application.Routes;

public sealed record RouteVillage(int Id, string Name, double Latitude, double Longitude);
public sealed record RouteCost(double DistanceKm, double? DurationMinutes);
public sealed class RouteCostMatrix
{
    private readonly RouteCost[,] _costs;
    public int Count => _costs.GetLength(0);
    public RouteCostMatrix(RouteCost[,] costs)
    {
        if (costs.GetLength(0) != costs.GetLength(1)) throw new ArgumentException("Route matrix must be square.", nameof(costs));
        _costs = costs;
    }

    public RouteCost this[int from, int to] => _costs[from, to];

    public double PathCost(IReadOnlyList<int> route, bool returnToStart)
    {
        double sum = 0;
        for (var i = 1; i < route.Count; i++) sum += _costs[route[i - 1], route[i]].DistanceKm;
        if (returnToStart && route.Count > 1) sum += _costs[route[^1], route[0]].DistanceKm;
        return sum;
    }
}
