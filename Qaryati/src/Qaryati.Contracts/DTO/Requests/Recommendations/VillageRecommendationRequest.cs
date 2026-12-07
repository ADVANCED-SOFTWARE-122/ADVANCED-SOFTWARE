
namespace Qaryati.Contracts.DTO.Requests.Recommendations;

public class VillageRecommendationRequest
{
    public int Limit { get; set; } = 10;
    public double MaxDistanceKm { get; set; } = 50;
    public double GeographicWeight { get; set; } = 0.40;
    public double PopulationWeight { get; set; } = 0.25;
    public double AgricultureWeight { get; set; } = 0.20;
    public double HeritageWeight { get; set; } = 0.15;
}

