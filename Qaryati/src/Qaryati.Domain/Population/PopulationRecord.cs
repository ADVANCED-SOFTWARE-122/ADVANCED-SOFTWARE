
using System.ComponentModel.DataAnnotations;
using Qaryati.Domain.Sources;
using Qaryati.Domain.Villages;

namespace Qaryati.Domain.Population;

public class PopulationRecord
{
    public int Id { get; set; }

    public int VillageId { get; set; }

    public Village Village { get; set; } = null!;

    [Range(0, int.MaxValue)]
    public int Population { get; set; }

    [Range(1, 2200)]
    public int ReferenceYear { get; set; }

    public int? SourceId { get; set; }

    public InformationSource? Source { get; set; }

    public string? Notes { get; set; }

}
