
using Qaryati.Contracts.DTO.Requests.PopulationAnalytics;
using Qaryati.Contracts.DTO.Responses.PopulationAnalytics;

namespace Qaryati.Application.PopulationAnalytics;

public interface IPopulationGrowthStrategy
{
    string Key { get; }
    double? Calculate(int startingPopulation, int endingPopulation, int years);
}
public interface IPopulationAnalyticsService
{
    Task<VillagePopulationAnalyticsResponse> AnalyzeAsync(int villageId, PopulationAnalyticsRequest request, CancellationToken ct = default);
    Task<PopulationComparisonResponse> CompareAsync(ComparePopulationGrowthRequest request, CancellationToken ct = default);
}
