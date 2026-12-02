
using Qaryati.Contracts.DTO.Requests.GeoAnomalies;

namespace Qaryati.Application.GeoAnomalies.Strategies;

public sealed class IsolatedVillageStrategy : IGeoAnomalyStrategy
{
    public string Key => "isolated";

    public IReadOnlyList<GeoAnomalyFinding> Detect(IReadOnlyList<GeoObservation> observations,
        DetectGeoAnomaliesRequest request, CancellationToken ct)
    {
        var points = GeoAnomalyMath.ValidLocations(observations);
        var results = new List<GeoAnomalyFinding>();

        foreach (var point in points)
        {
            ct.ThrowIfCancellationRequested();

            var nearest = points.Where(x => x.VillageId != point.VillageId)
                .Select(x => GeoAnomalyMath.DistanceKm(point, x))
                .DefaultIfEmpty(double.PositiveInfinity).Min();

            if (double.IsPositiveInfinity(nearest) || nearest <= request.IsolationDistanceKm) continue;

            results.Add(new(point, "isolated-village", "medium",
                $"Nearest other village is {nearest:0.###} km away.", Math.Round(nearest, 3)));
        }

        return results;
    }
}
