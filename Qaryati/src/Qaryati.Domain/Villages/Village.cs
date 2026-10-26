using Qaryati.Domain.Economy;
using Qaryati.Domain.Facilities;
using Qaryati.Domain.Geography;
using Qaryati.Domain.Heritage;
using Qaryati.Domain.History;
using Qaryati.Domain.Population;
using Microsoft.EntityFrameworkCore;
namespace Qaryati.Domain.Villages;

[Index(nameof(Slug), IsUnique = true)]
public class Village
{
    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string Governorate { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public List<VillageName> AlternativeNames { get; private set; } = [];
     public List<VillageLocation> Locations { get; private set; } = [];
     public List<VillageRelationship> Relationships { get; private set; } = [];


public List<PopulationRecord> PopulationRecords { get; private set; } = [];

public List<HistoricalEvent> HistoricalEvents { get; private set; } = [];

public List<HeritageSite> HeritageSites { get; private set; } = [];

public List<CulturalCharacteristic> CulturalCharacteristics { get; private set; } = [];

public List<EconomicActivity> EconomicActivities { get; private set; } = [];

public List<PublicFacility> PublicFacilities { get; private set; } = [];

    private Village()
    {
    }
}
