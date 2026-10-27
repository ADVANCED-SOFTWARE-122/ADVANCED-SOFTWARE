
using System.ComponentModel.DataAnnotations;

namespace Qaryati.Contracts.DTO.Requests.Villages;

public class CreateVillageRequest
{
    [Required]
    [MaxLength(150)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [RegularExpression(
        @"^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "Slug must contain lowercase letters, numbers, and single hyphens.")]
    public string Slug { get; init; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Governorate { get; init; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; init; }
}
