
namespace Qaryati.Contracts.DTO.Responses.Geography;

public class GeoSearchVillageResponse
{
    public int VillageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Governorate { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? Elevation { get; set; }
    public double DistanceKm { get; set; }
}
