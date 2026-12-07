
namespace Qaryati.Contracts.DTO.Responses.Geography;

public class VillageLocationResponse
{
    public int Id { get; set; }
    public int VillageId { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? Description { get; set; }
    public double? Elevation { get; set; }
    public double? Area { get; set; }

    public string? GoogleMapsUrl => Latitude.HasValue && Longitude.HasValue ? $"https://www.google.com/maps/search/?api=1&query={Latitude.Value},{Longitude.Value}" : null;
}
