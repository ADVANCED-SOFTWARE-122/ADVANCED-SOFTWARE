
using Qaryati.Contracts.DTO.Requests.GeoAnomalies;

namespace Qaryati.Application.GeoAnomalies.Strategies;

public sealed class StatisticalOutlierStrategy : IGeoAnomalyStrategy
{
    public string Key => "outlier";

    public IReadOnlyList<GeoAnomalyFinding> Detect(IReadOnlyList<GeoObservation> observations,
        DetectGeoAnomaliesRequest request, CancellationToken ct)
    {
        var points = GeoAnomalyMath.ValidLocations(observations);
        if (points.Select(x => x.VillageId).Distinct().Count() < 5) return [];

        var nearest = new double[points.Count];

        for (var i = 0; i < points.Count; i++)
        {
            ct.ThrowIfCancellationRequested();

            var index = i;
            nearest[i] = points.Where(x => x.VillageId != points[index].VillageId)
                .Min(x => GeoAnomalyMath.DistanceKm(points[index], x));
        }

        var median = GeoAnomalyMath.Median(nearest);
        var mad = GeoAnomalyMath.Median(nearest.Select(x => Math.Abs(x - median)));

        var threshold = mad <= 1e-9
            ? Math.Max(1, median * request.OutlierMultiplier)
            : median + request.OutlierMultiplier * 1.4826 * mad;

        var findings = new List<GeoAnomalyFinding>();

        for (var i = 0; i < points.Count; i++)
        {
            if (nearest[i] <= threshold) continue;

            findings.Add(new(points[i], "distance-outlier", "medium",
                $"Nearest-neighbor distance {nearest[i]:0.###} km exceeds robust threshold {threshold:0.###} km.",
                Math.Round(nearest[i], 3)));
        }

        return findings;
    }
}
