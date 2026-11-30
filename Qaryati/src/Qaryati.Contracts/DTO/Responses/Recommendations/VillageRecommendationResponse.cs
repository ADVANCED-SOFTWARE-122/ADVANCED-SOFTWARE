
namespace Qaryati.Contracts.DTO.Responses.Recommendations;

public class VillageRecommendationResponse
{
    public int VillageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Governorate { get; set; } = string.Empty;
    public double Score { get; set; }
    public double? DistanceKm { get; set; }
    public double? GeographicSimilarity { get; set; }
    public double? PopulationSimilarity { get; set; }
    public double? AgricultureSimilarity { get; set; }
    public double? HeritageSimilarity { get; set; }
    public int EvidenceCount { get; set; }
    public List<string> Reasons { get; set; } = [];
}
