
namespace Qaryati.Contracts.DTO.Responses.PopulationAnalytics;

public sealed record PopulationPointResponse(int Year, int Population);
public sealed record PopulationGrowthPeriodResponse(int FromYear, int ToYear, int Years, int FromPopulation, int ToPopulation, long AbsoluteChange, double? GrowthPercent);
public sealed record VillagePopulationAnalyticsResponse(int VillageId, string VillageName, string Strategy, int RecordCount, int? FirstYear, int? LastYear, long? TotalChange, double? OverallGrowthPercent, IReadOnlyList<PopulationPointResponse> History, IReadOnlyList<PopulationGrowthPeriodResponse> Periods);
public sealed record VillagePopulationComparisonItem(int VillageId, string VillageName, int RecordCount, int? FirstYear, int? LastYear, long? TotalChange, double? OverallGrowthPercent);
public sealed record PopulationComparisonResponse(string Strategy, IReadOnlyList<VillagePopulationComparisonItem> Villages);
