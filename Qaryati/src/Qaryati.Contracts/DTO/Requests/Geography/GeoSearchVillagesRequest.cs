
namespace Qaryati.Contracts.DTO.Requests.Geography;

public class GeoSearchVillagesRequest
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double RadiusKm { get; set; } = 10;
    public double? MinElevation { get; set; }
    public double? MaxElevation { get; set; }
    public string? Governorate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
