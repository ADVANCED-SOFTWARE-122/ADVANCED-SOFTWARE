
using Qaryati.Contracts.Enums.Facilities;

namespace Qaryati.Contracts.DTO.Responses.Facilities;

public class PublicFacilityResponse
{
    public int Id { get; set; }

    public int VillageId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public FacilityType Type { get; set; }

    public string? LocationDescription { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }
}
