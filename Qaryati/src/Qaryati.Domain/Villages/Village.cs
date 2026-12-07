using Microsoft.EntityFrameworkCore;
using Qaryati.Domain.Economy;
using Qaryati.Domain.Facilities;
using Qaryati.Domain.Geography;
using Qaryati.Domain.Heritage;
using Qaryati.Domain.History;
using Qaryati.Domain.Population;

namespace Qaryati.Domain.Villages;

[Index(nameof(Slug), IsUnique = true)]
public class Village
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Governorate { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public List<VillageName> AlternativeNames { get; set; } = [];

    public List<VillageLocation> Locations { get; set; } = [];

    public List<VillageRelationship> Relationships { get; set; } = [];

    public List<PopulationRecord> PopulationRecords { get; set; } = [];

    public List<HistoricalEvent> HistoricalEvents { get; set; } = [];

    public List<HeritageSite> HeritageSites { get; set; } = [];

    public List<CulturalCharacteristic> CulturalCharacteristics { get; set; } = [];

    public List<EconomicActivity> EconomicActivities { get; set; } = [];

    public List<PublicFacility> PublicFacilities { get; set; } = [];

    public List<VillageImage> Images { get; set; } = [];
}
