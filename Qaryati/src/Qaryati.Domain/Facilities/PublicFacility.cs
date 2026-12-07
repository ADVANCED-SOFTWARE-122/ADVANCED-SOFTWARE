
using System.ComponentModel.DataAnnotations;
using Qaryati.Domain.Enums;
using Qaryati.Domain.Villages;

namespace Qaryati.Domain.Facilities;

public class PublicFacility
{
    public int Id { get; private set; }
    public int VillageId { get; private set; }

    public Village Village { get; private set; } = null!;
    [Required]
    [MaxLength(200)]
    public string Name { get; private set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; private set; }

    public FacilityType Type { get; private set; }

    [MaxLength(500)]
    public string? LocationDescription { get; private set; }

    [Range(-90, 90)]
    public double? Latitude { get; private set; }

    [Range(-180, 180)]
    public double? Longitude { get; private set; }

    private PublicFacility() { }

    public PublicFacility(
        int villageId,
        string name,
        FacilityType type,
        string? description = null,
        string? locationDescription = null,
        double? latitude = null,
        double? longitude = null)
    {
        VillageId = villageId;
        Name = name;
        Type = type;
        Description = description;
        LocationDescription = locationDescription;
        Latitude = latitude;
        Longitude = longitude;
    }

    public void Update(
        string name,
        FacilityType type,
        string? description,
        string? locationDescription,
        double? latitude,
        double? longitude)
    {
        Name = name;
        Type = type;
        Description = description;
        LocationDescription = locationDescription;
        Latitude = latitude;
        Longitude = longitude;
    }

}
