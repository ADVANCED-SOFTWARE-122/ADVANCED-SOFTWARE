
namespace Qaryati.Application.PopulationDensity;

public sealed record DensityVillage(int Id, string Name, string Governorate);
public sealed record DensityPopulation(int Id, int VillageId, int Year, int Population);
public sealed record DensityArea(int Id, int VillageId, double? Area);
public sealed record DensitySnapshot(IReadOnlyList<DensityVillage> Villages, IReadOnlyList<DensityPopulation> Populations, IReadOnlyList<DensityArea> Areas);
