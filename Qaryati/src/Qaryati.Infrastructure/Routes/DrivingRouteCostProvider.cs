
using Qaryati.Application.Exceptions;
using Qaryati.Application.Routes;
using Qaryati.Application.Services.Interfaces;

namespace Qaryati.Infrastructure.Routes;

public sealed class DrivingRouteCostProvider(
IVillageRouteService googleRoutes) : IRouteCostProvider
{
    public string Key => "driving";

    public async Task<RouteCostMatrix> BuildAsync(
    IReadOnlyList<RouteVillage> villages,
    CancellationToken ct)
    {
        var costs = new RouteCost[villages.Count, villages.Count];

        for (var i = 0; i < villages.Count; i++)
        {
            for (var j = 0; j < villages.Count; j++)
            {
                ct.ThrowIfCancellationRequested();

                if (i == j)
                {
                    costs[i, j] = new RouteCost(0, 0);
                    continue;
                }

                try
                {
                    var a = villages[i];
                    var b = villages[j];

                    var result = await googleRoutes.CalculateAsync(
                    a.Latitude,
                    a.Longitude,
                    b.Latitude,
                    b.Longitude).WaitAsync(ct);

                    if (result.DistanceMeters < 0 ||
                    !double.IsFinite(result.DurationSeconds) || result.DurationSeconds < 0)
                    {
                        throw new RouteCostUnavailableException("Routing provider returned invalid distance or duration.");
                    }

                    costs[i, j] = new RouteCost(
                    result.DistanceMeters / 1000d,
                    result.DurationSeconds / 60d);
                }
                catch (OperationCanceledException)
                when (ct.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                when (ex is not RouteCostUnavailableException)
                {
                    throw new RouteCostUnavailableException(
                    $"Driving route unavailable between villages " +
                    $"{villages[i].Id} and {villages[j].Id}: {ex.Message}");
                }
            }
        }

        return new RouteCostMatrix(costs);
    }
}
