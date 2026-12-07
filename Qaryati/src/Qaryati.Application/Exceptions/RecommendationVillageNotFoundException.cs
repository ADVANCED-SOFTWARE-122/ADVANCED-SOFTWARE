
namespace Qaryati.Application.Recommendations;

public sealed class RecommendationVillageNotFoundException(int villageId) : Exception($"Village {villageId} was not found.");
