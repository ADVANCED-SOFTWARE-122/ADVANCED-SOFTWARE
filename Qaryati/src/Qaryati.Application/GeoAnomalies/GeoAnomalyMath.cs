
namespace Qaryati.Application.GeoAnomalies;

public static class GeoAnomalyMath
{
    public static bool IsValid(GeoObservation x) => x.Latitude is >= -90 and <= 90 &&
        x.Longitude is >= -180 and <= 180 && double.IsFinite(x.Latitude.Value) &&
        double.IsFinite(x.Longitude.Value) && (x.Latitude.Value != 0 || x.Longitude.Value != 0);

    public static double DistanceKm(GeoObservation a, GeoObservation b)
    {
        const double rad = Math.PI / 180;
        var dLat = (b.Latitude!.Value - a.Latitude!.Value) * rad;
        var dLon = (b.Longitude!.Value - a.Longitude!.Value) * rad;
        var h = Math.Pow(Math.Sin(dLat / 2), 2) + Math.Cos(a.Latitude.Value * rad) *
            Math.Cos(b.Latitude.Value * rad) * Math.Pow(Math.Sin(dLon / 2), 2);
        return 6371.0088 * 2 * Math.Asin(Math.Sqrt(Math.Clamp(h, 0, 1)));
    }

    public static double Median(IEnumerable<double> values)
    {
        var sorted = values.Order().ToArray();
        if (sorted.Length == 0) throw new ArgumentException("Median requires at least one value.");
        var mid = sorted.Length / 2;
        return sorted.Length % 2 == 1 ? sorted[mid] : (sorted[mid - 1] + sorted[mid]) / 2;
    }

    public static IReadOnlyList<GeoObservation> ValidLocations(IReadOnlyList<GeoObservation> observations) =>
        observations.Where(x => x.LocationId.HasValue && IsValid(x)).ToArray();
}
