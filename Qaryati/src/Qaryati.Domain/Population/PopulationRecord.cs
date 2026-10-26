
using System.ComponentModel.DataAnnotations;
using Qaryati.Domain.Sources;
using Qaryati.Domain.Villages;

namespace Qaryati.Domain.Population;

public class PopulationRecord
{
    public int Id { get; private set; }

    public int VillageId { get; private set; }

    public Village Village { get; private set; } = null!;

    [Range(0, int.MaxValue)]
    public int Population { get; private set; }

    [Range(1, 2200)]
    public int ReferenceYear { get; private set; }

    public int? SourceId { get; private set; }

    public InformationSource? Source { get; private set; }

    public string? Notes { get; private set; }

    private PopulationRecord()
    {
    }

    public PopulationRecord(int villageId, int population,int referenceYear,int? sourceId = null,string? notes = null)
    {
        VillageId = villageId;
        Population = population;
        ReferenceYear = referenceYear;
        SourceId = sourceId;
        Notes = notes;
    }
}
