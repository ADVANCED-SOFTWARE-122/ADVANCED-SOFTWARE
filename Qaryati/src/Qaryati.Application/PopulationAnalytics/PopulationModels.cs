
namespace Qaryati.Application.PopulationAnalytics;

public sealed record PopulationVillage(int Id, string Name);

public sealed record PopulationObservation(int Id, int VillageId, int Year, int Population);

public sealed record PopulationAnalyticsSnapshot(IReadOnlyList<PopulationVillage> Villages, IReadOnlyList<PopulationObservation> Records);
