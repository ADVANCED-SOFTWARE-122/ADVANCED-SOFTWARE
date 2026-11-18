
using Qaryati.Contracts.DTO.Requests.Economy;
using Qaryati.Contracts.DTO.Responses.Economy;

namespace Qaryati.Application.Economy.Interfaces;

public interface IEconomicActivityService
{
    Task<List<EconomicActivityResponse>> GetByVillageAsync(int villageId);

    Task<EconomicActivityResponse> GetByIdAsync(int villageId, int id);

    Task<EconomicActivityResponse> CreateAsync(
        int villageId,
        CreateEconomicActivityRequest request);

    Task<EconomicActivityResponse> UpdateAsync(
        int villageId,
        int id,
        UpdateEconomicActivityRequest request);

    Task DeleteAsync(int villageId, int id);
}
