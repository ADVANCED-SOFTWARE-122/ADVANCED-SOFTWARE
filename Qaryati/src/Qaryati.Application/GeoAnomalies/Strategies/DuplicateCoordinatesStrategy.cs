
using Qaryati.Contracts.DTO.Requests.GeoAnomalies;

namespace Qaryati.Application.GeoAnomalies.Strategies;

public sealed class DuplicateCoordinatesStrategy : IGeoAnomalyStrategy
{
    public string Key => "duplicate";

    public IReadOnlyList<GeoAnomalyFinding> Detect(IReadOnlyList<GeoObservation> observations,
        DetectGeoAnomaliesRequest request, CancellationToken ct)
    {
        var points = GeoAnomalyMath.ValidLocations(observations);
        var findings = new List<GeoAnomalyFinding>();

        for (var i = 0; i < points.Count; i++)
        {
            ct.ThrowIfCancellationRequested();

            for (var j = i + 1; j < points.Count; j++)
            {
                if (points[i].VillageId == points[j].VillageId) continue;

                var meters = GeoAnomalyMath.DistanceKm(points[i], points[j]) * 1000;
                if (meters > request.DuplicateRadiusMeters) continue;

                findings.Add(new(points[i], "duplicate-coordinate", "medium",
                    $"Coordinate is within {request.DuplicateRadiusMeters:0.##} m of village {points[j].VillageId}.",
                    Math.Round(meters, 2), points[j].VillageId));
            }
        }

        return findings;
    }
}
