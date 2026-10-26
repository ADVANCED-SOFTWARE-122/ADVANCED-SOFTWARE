using System.ComponentModel.DataAnnotations;
using Qaryati.Domain.Villages;

namespace Qaryati.Domain.Geography;

public class VillageLocation
{
    public int Id { get; private set; }

    public int VillageId { get; private set; }
    

    public Village Village { get; private set; } = null!;

    [Range(-90, 90)]
    public double? Latitude { get; private set; }

    [Range(-180, 180)]
    public double? Longitude { get; private set; }

    public string? Description { get; private set; }

    public double? Elevation { get; private set; }

    [Range(0, double.MaxValue)]
    public double? Area { get; private set; }

    private VillageLocation() { }

    public VillageLocation( int villageId,double? latitude, double? longitude,string? description = null, double? elevation = null, double? area = null)
    {
        VillageId = villageId;
        Latitude = latitude;
        Longitude = longitude;
        Description = description;
        Elevation = elevation;
        Area = area;
    }
}