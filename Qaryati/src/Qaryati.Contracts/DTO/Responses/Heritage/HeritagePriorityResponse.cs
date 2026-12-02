namespace Qaryati.Contracts.DTO.Responses.Heritage;

public class HeritagePriorityResponse
{
    public int Rank { get; set; }
    public int SiteId { get; set; }
    public int VillageId { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public string VillageName { get; set; } = string.Empty;
    public string Governorate { get; set; } = string.Empty;
    public double PriorityScore { get; set; }
    public string PriorityLevel { get; set; } = string.Empty;
    public double EvidencePenalty { get; set; }
    public double EvidenceConfidence { get; set; }
    public int VillageHistoricalSourceCount { get; set; }
    public int VillageImageCount { get; set; }
    public double MinimumScore { get; set; }
    public double MaximumScore { get; set; }
    public int MinimumRank { get; set; }
    public int MaximumRank { get; set; }
    public bool RankingStable { get; set; }
    public List<string> Reasons { get; set; } = [];
}
