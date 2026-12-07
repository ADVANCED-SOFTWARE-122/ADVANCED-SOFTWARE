
namespace Qaryati.Application.Geography;

public static class GeoDistance
{
    public const double EarthRadiusKm = 6371.0088;

    public static double HaversineKm(double latitude1, double longitude1, double latitude2, double longitude2)
    {
        const double rad = Math.PI / 180d;
        var dLat = (latitude2 - latitude1) * rad;
        var dLon = (longitude2 - longitude1) * rad;
        var a = Math.Pow(Math.Sin(dLat / 2), 2) + Math.Cos(latitude1 * rad) * Math.Cos(latitude2 * rad) * Math.Pow(Math.Sin(dLon / 2), 2);
        return 2 * EarthRadiusKm * Math.Asin(Math.Sqrt(Math.Clamp(a, 0, 1)));
    }

    public static (double MinLat, double MaxLat, double MinLon, double MaxLon, bool CrossesDateline, bool AllLongitudes) BoundingBox(double latitude, double longitude, double radiusKm)
    {
        var deltaLat = radiusKm / EarthRadiusKm * 180 / Math.PI;
        var minLat = Math.Max(-90, latitude - deltaLat);
        var maxLat = Math.Min(90, latitude + deltaLat);
        if (minLat <= -90 || maxLat >= 90) return (minLat, maxLat, -180, 180, false, true);

        var cos = Math.Cos(Math.Max(Math.Abs(minLat), Math.Abs(maxLat)) * Math.PI / 180);
        if (cos <= 0)
            return (minLat, maxLat, -180, 180, false, true);

        var deltaLon = radiusKm / EarthRadiusKm / cos * 180 / Math.PI;
        if (deltaLon >= 180) return (minLat, maxLat, -180, 180, false, true);
        var minLon = NormalizeLongitude(longitude - deltaLon);
        var maxLon = NormalizeLongitude(longitude + deltaLon);
        return (minLat, maxLat, minLon, maxLon, minLon > maxLon, false);
    }

    private static double NormalizeLongitude(double longitude)
    {
        var value = (longitude + 180) % 360;
        if (value < 0) value += 360;
        return value - 180;
    }
}
