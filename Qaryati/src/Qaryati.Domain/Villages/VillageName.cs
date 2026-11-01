using System.ComponentModel.DataAnnotations;
using Qaryati.Domain.Enums;
using Qaryati.Domain.Sources;

namespace Qaryati.Domain.Villages;

public class VillageName
{
    public int Id { get; set; }

    public int VillageId { get; set; }
    public Village Village { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Language { get; set; } = string.Empty;

    public VillageNameType Type { get; set; }

    public int? SourceId { get; set; }
    public InformationSource? Source { get; set; }
}
