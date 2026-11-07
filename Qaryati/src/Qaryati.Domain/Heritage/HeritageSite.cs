using System.ComponentModel.DataAnnotations;
using Qaryati.Domain.Enums;
using Qaryati.Domain.Villages;

namespace Qaryati.Domain.Heritage;

public class HeritageSite
{
    public int Id { get; private set; }

    public int VillageId { get; private set; }

    public Village Village { get; private set; } = null!;

    [Required]
    [MaxLength(150)]
    public string Name { get; private set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; private set; }

    public HeritageSiteType Type { get; private set; }

    [Range(-90, 90)]
    public double? Latitude { get; private set; }

    [Range(-180, 180)]
    public double? Longitude { get; private set; }

    private HeritageSite() { }

    public HeritageSite(int villageId, string name, HeritageSiteType type, string? description = null, double? latitude = null, double? longitude = null)
    {
        VillageId = villageId;
        Name = name;
        Type = type;
        Description = description;
        Latitude = latitude;
        Longitude = longitude;
    }
}
