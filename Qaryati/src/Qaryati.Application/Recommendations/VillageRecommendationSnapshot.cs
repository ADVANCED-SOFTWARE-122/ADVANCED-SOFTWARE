
namespace Qaryati.Application.Recommendations;

public sealed record VillageCoordinate(double Latitude, double Longitude);

public sealed record VillageRecommendationSnapshot(int Id, string Name, string Governorate, IReadOnlyList<VillageCoordinate> Locations, int? LatestPopulation, IReadOnlyCollection<string> AgriculturalActivities, IReadOnlyCollection<int> HeritageTypes);
