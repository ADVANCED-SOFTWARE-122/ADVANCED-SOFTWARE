
using Qaryati.Contracts.DTO.Requests.GeoAnomalies;

namespace Qaryati.Application.GeoAnomalies.Strategies;

public sealed class InvalidCoordinatesStrategy : IGeoAnomalyStrategy
{
    public string Key => "invalid";

    public IReadOnlyList<GeoAnomalyFinding> Detect(IReadOnlyList<GeoObservation> observations,
        DetectGeoAnomaliesRequest request, CancellationToken ct)
    {
        var results = new List<GeoAnomalyFinding>();

        foreach (var point in observations)
        {
            ct.ThrowIfCancellationRequested();

            if (!point.LocationId.HasValue)
            {
                results.Add(new(point, "missing-location", "high", "Village has no location record."));
                continue;
            }

            if (!point.Latitude.HasValue || !point.Longitude.HasValue)
            {
                results.Add(new(point, "missing-coordinate", "high", "Latitude or longitude is missing."));
                continue;
            }

            var lat = point.Latitude.Value;
            var lon = point.Longitude.Value;

            if (!double.IsFinite(lat) || !double.IsFinite(lon) || lat is < -90 or > 90 || lon is < -180 or > 180)
            {
                var swap = double.IsFinite(lat) && double.IsFinite(lon) &&
                    lon is >= -90 and <= 90 && lat is >= -180 and <= 180;

                results.Add(new(point, "invalid-coordinate", "high", swap
                    ? "Coordinate is outside valid ranges; swapping latitude and longitude might help."
                    : "Latitude or longitude is outside valid geographic ranges."));
                continue;
            }

            if (lat == 0 && lon == 0)
                results.Add(new(point, "zero-coordinate", "medium",
                    "Location is at (0,0); check for placeholder coordinates."));
        }

        return results;
    }
}
