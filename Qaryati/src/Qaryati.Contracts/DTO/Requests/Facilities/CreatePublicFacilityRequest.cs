
using System.ComponentModel.DataAnnotations;
using Qaryati.Contracts.Enums.Facilities;

namespace Qaryati.Contracts.DTO.Requests.Facilities;

public class CreatePublicFacilityRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required]
    [EnumDataType(typeof(FacilityType))]
    public FacilityType? Type { get; set; }

    [MaxLength(500)]
    public string? LocationDescription { get; set; }

    [Range(-90, 90)]
    public double? Latitude { get; set; }

    [Range(-180, 180)]
    public double? Longitude { get; set; }
}
