
using System.ComponentModel.DataAnnotations;
using Qaryati.Domain.Villages;

namespace Qaryati.Domain.Geography;

public class VillageLocation
{
    public int Id { get; set; }

    public int VillageId { get; set; }

    public Village Village { get; set; } = null!;

    [Range(-90, 90)]
    public double? Latitude { get; set; }

    [Range(-180, 180)]
    public double? Longitude { get; set; }

    public string? Description { get; set; }

    public double? Elevation { get; set; }

    [Range(0, double.MaxValue)]
    public double? Area { get; set; }
}
