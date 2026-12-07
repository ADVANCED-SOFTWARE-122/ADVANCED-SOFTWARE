
namespace Qaryati.Application.PopulationAnalytics;

public sealed class PopulationAnalyticsVillageNotFoundException(int villageId) : Exception($"Village {villageId} was not found.");
