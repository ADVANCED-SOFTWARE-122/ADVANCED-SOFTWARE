
using Qaryati.Application.Routes;

namespace Qaryati.Infrastructure.Routes;

public sealed class StraightLineRouteCostProvider : IRouteCostProvider
{
    public string Key => "straight-line";

    public Task<RouteCostMatrix> BuildAsync(
        IReadOnlyList<RouteVillage> villages,
        CancellationToken ct)
    {
        var costs = new RouteCost[villages.Count, villages.Count];

        for (var i = 0; i < villages.Count; i++)
        {
            for (var j = 0; j < villages.Count; j++)
            {
                ct.ThrowIfCancellationRequested();

                var a = villages[i];
                var b = villages[j];

                costs[i, j] = new RouteCost(
                    Haversine(
                        a.Latitude,
                        a.Longitude,
                        b.Latitude,
                        b.Longitude),
                    null);
            }
        }

        return Task.FromResult(new RouteCostMatrix(costs));
    }

    private static double Haversine(
        double lat1,
        double lon1,
        double lat2,
        double lon2)
    {
        const double rad = Math.PI / 180;

        var dLat = (lat2 - lat1) * rad;
        var dLon = (lon2 - lon1) * rad;

        var a = Math.Pow(Math.Sin(dLat / 2), 2) +
            Math.Cos(lat1 * rad) *
            Math.Cos(lat2 * rad) *
            Math.Pow(Math.Sin(dLon / 2), 2);

        return 6371.0088 * 2 *
            Math.Asin(Math.Sqrt(Math.Clamp(a, 0, 1)));
    }
}
