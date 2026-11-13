
using System.ComponentModel.DataAnnotations;
using Qaryati.Domain.Sources;
using Qaryati.Domain.Villages;

namespace Qaryati.Domain.History;

public class HistoricalEvent
{
    public int Id { get; set; }

    public int VillageId { get; set; }

    public Village Village { get; set; } = null!;

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(3000)]
    public string Description { get; set; } = string.Empty;

    public DateTime? EventDate { get; set; }

    public bool IsApproximateDate { get; set; }

    public int? SourceId { get; set; }

    public InformationSource? Source { get; set; }
}
