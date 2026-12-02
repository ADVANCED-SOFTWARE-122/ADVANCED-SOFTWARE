
namespace Qaryati.Application.Clustering;

public static class GeoMath
{
    public const double EarthRadiusKm = 6371.0088;
    private const double Rad = Math.PI / 180;

    public static double DistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        var dLat = (lat2 - lat1) * Rad;
        var dLon = (lon2 - lon1) * Rad;
        var a = Math.Pow(Math.Sin(dLat / 2), 2) + Math.Cos(lat1 * Rad) * Math.Cos(lat2 * Rad) * Math.Pow(Math.Sin(dLon / 2), 2);
        return 2 * EarthRadiusKm * Math.Asin(Math.Sqrt(Math.Clamp(a, 0, 1)));
    }

    public static (double Latitude, double Longitude) Centroid(IEnumerable<(double Latitude, double Longitude)> coordinates)
    {
        double x = 0, y = 0, z = 0;
        var count = 0;

        foreach (var (latitude, longitude) in coordinates)
        {
            var lat = latitude * Rad;
            var lon = longitude * Rad;
            x += Math.Cos(lat) * Math.Cos(lon);
            y += Math.Cos(lat) * Math.Sin(lon);
            z += Math.Sin(lat);
            count++;
        }

        if (count == 0) throw new ArgumentException("Cannot calculate an empty centroid.");
        var horizontal = Math.Sqrt(x * x + y * y);
        if (horizontal < 1e-12 && Math.Abs(z) < 1e-12)
            throw new InvalidOperationException("Centroid is undefined for antipodal coordinates.");
        return (Math.Atan2(z, horizontal) / Rad, Math.Atan2(y, x) / Rad);
    }
}
