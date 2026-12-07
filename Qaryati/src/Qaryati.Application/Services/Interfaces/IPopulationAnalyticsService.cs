

namespace Qaryati.Application.Services.Interfaces;

using Qaryati.Contracts.DTO.Requests.PopulationAnalytics;
using Qaryati.Contracts.DTO.Responses.PopulationAnalytics;

public interface IPopulationAnalyticsService
{
    Task<VillagePopulationAnalyticsResponse> AnalyzeAsync(int villageId, PopulationAnalyticsRequest request, CancellationToken ct = default);
    Task<PopulationComparisonResponse> CompareAsync(ComparePopulationGrowthRequest request, CancellationToken ct = default);
}
