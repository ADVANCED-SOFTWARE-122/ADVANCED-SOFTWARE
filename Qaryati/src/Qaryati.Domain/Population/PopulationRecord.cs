using System.ComponentModel.DataAnnotations;

namespace Qaryati.Domain.Population;

public class PopulationRecord
{
    public int Id { get; private set; }
    public int VillageId { get; private set; }
    [Range(0, int.MaxValue)]
    public int Population { get; private set; }
    [Range(1, 2200)]
    public int ReferenceYear { get; private set; }
    public string? Notes { get; private set; }
    private PopulationRecord() { }
    public PopulationRecord(int villageId, int population,int referenceYear,string? notes = null)
    {
        VillageId = villageId;
        Population = population;
        ReferenceYear = referenceYear;
        Notes = notes;
    }
}