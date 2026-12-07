
namespace Qaryati.Application.Routes.Strategies;

public sealed class TwoOptRouteStrategy : IRouteOrderingStrategy
{
    public string Key => "two-opt";

    public int[] Optimize(RouteCostMatrix matrix, int startIndex, bool returnToStart, CancellationToken ct)
    {
        var route = new NearestNeighborRouteStrategy().Optimize(matrix, startIndex, returnToStart, ct);
        var best = matrix.PathCost(route, returnToStart);
        const double epsilon = 1e-9;
        var improved = true;
        while (improved)
        {
            ct.ThrowIfCancellationRequested();
            improved = false;
            for (var i = 1; i < route.Length - 1 && !improved; i++)
            {
                for (var j = i + 1; j < route.Length; j++)
                {
                    ct.ThrowIfCancellationRequested();
                    var candidate = (int[])route.Clone();
                    Array.Reverse(candidate, i, j - i + 1);
                    var cost = matrix.PathCost(candidate, returnToStart);
                    if (cost >= best - epsilon) continue;
                    best = cost;
                    route = candidate;
                    improved = true;
                    break;
                }
            }
        }

        return route;
    }
}
