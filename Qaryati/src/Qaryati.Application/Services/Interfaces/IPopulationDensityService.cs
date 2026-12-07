using Qaryati.Contracts.DTO.Requests.PopulationDensity;
using Qaryati.Contracts.DTO.Responses.PopulationDensity;

public interface IPopulationDensityService
{
    Task<VillageDensityResponse> GetVillageAsync(int villageId, VillageDensityRequest request, CancellationToken ct = default);
    Task<DensityComparisonResponse> CompareAsync(CompareVillageDensityRequest request, CancellationToken ct = default);
}
