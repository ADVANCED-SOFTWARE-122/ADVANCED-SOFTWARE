
namespace Qaryati.Contracts.DTO.Requests.GeoAnomalies;

public sealed class DetectGeoAnomaliesRequest
{
    public string Strategy { get; set; } = "all";
    public string? Governorate { get; set; }
    public double DuplicateRadiusMeters { get; set; } = 20;
    public double IsolationDistanceKm { get; set; } = 15;
    public double OutlierMultiplier { get; set; } = 3;
}
