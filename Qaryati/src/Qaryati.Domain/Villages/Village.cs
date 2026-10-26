using Qaryati.Domain.Geography;

namespace Qaryati.Domain.Villages;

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

    private Village()
    {
    }
}
