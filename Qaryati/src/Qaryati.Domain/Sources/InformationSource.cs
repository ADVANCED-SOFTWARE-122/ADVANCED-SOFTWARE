using System.ComponentModel.DataAnnotations;
using Qaryati.Domain.Population;
using Qaryati.Domain.Villages;

namespace Qaryati.Domain.Sources;

public class InformationSource
{
    public int Id { get; set; }

    [Required, MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Publisher { get; set; }

    [Url, MaxLength(2000)]
    public string? Url { get; set; }

    public DateTime? PublishedAtUtc { get; set; }

    public DateTime AccessedAtUtc { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }

    public List<VillageName> VillageNames { get; set; } = [];

    public List<PopulationRecord> PopulationRecords { get; set; } = [];
}
