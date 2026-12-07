
using System.ComponentModel.DataAnnotations;

namespace Qaryati.Contracts.DTO.Requests.Geography;

public class CreateVillageLocationRequest : IValidatableObject
{
    [Range(-90, 90)]
    public double? Latitude { get; set; }

    [Range(-180, 180)]
    public double? Longitude { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public double? Elevation { get; set; }

    [Range(0, double.MaxValue)]
    public double? Area { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Latitude.HasValue != Longitude.HasValue) yield return new ValidationResult("Latitude and longitude must both be provided or both be null.", [nameof(Latitude), nameof(Longitude)]);
    }
}
