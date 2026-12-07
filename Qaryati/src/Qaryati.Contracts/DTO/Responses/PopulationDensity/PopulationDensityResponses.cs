
namespace Qaryati.Contracts.DTO.Responses.PopulationDensity;

public sealed record VillageDensityResponse(int VillageId, string VillageName, string Governorate,
    int? ReferenceYear, int? Population, double? AreaKm2, double? DensityPerKm2, string Status);

public sealed record DensityComparisonItem(int Rank, VillageDensityResponse Village);

public sealed record DensityComparisonResponse(string Strategy, int? RequestedYear, string AreaUnit, int ComparedVillages, int RankedVillages, double? AverageDensityPerKm2, double? MedianDensityPerKm2, IReadOnlyList<DensityComparisonItem> Villages);
