
using System.ComponentModel.DataAnnotations;
using Qaryati.Domain.Population;
using Qaryati.Domain.Villages;

namespace Qaryati.Domain.Sources;

public class InformationSource
{
    public int Id { get; private set; }

    [Required, MaxLength(300)]
    public string Title { get; private set; } = string.Empty;

    [MaxLength(200)]
    public string? Publisher { get; private set; }

    [Url, MaxLength(2000)]
    public string? Url { get; private set; }

    public DateTime? PublishedAtUtc { get; private set; }

    public DateTime AccessedAtUtc { get; private set; }

    [MaxLength(2000)]
    public string? Notes { get; private set; }

    public List<VillageName> VillageNames { get; private set; } = [];

    public List<PopulationRecord> PopulationRecords { get; private set; } = [];

    private InformationSource()
    {
    }

    public InformationSource(string title,string? publisher = null,string? url = null,DateTime? publishedAtUtc = null, string? notes = null)
    {
        Title = title;
        Publisher = publisher;
        Url = url;
        PublishedAtUtc = publishedAtUtc;
        Notes = notes;
        AccessedAtUtc = DateTime.UtcNow;
    }
}
