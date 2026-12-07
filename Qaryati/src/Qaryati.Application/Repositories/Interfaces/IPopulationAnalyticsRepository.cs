using Qaryati.Application.PopulationAnalytics;

public interface IPopulationAnalyticsRepository
{
    Task<PopulationAnalyticsSnapshot> GetAsync(IReadOnlyCollection<int> villageIds, CancellationToken ct);
}
