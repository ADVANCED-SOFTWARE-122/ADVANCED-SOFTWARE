
namespace Qaryati.Application.PopulationDensity;

public sealed class DensityVillageNotFoundException(int villageId) : Exception($"Village {villageId} was not found.");
