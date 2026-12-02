namespace Qaryati.Application.HeritagePreservation;

public class HeritagePriorityCandidate
{
    public int SiteId { get; set; }
    public int VillageId { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public string VillageName { get; set; } = string.Empty;
    public string Governorate { get; set; } = string.Empty;
    public string? Description { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int VillageHistoricalSourceCount { get; set; }
    public int VillageImageCount { get; set; }
}
