using Qaryati.Contracts.DTO.Requests.Population;
using Qaryati.Contracts.DTO.Responses.Population;

namespace Qaryati.Application.Population.Interfaces;

public interface IPopulationRecordService
{
    Task<List<PopulationRecordResponse>> GetByVillageAsync(int villageId);
    Task<PopulationRecordResponse?> GetByIdAsync(int villageId, int id);
    Task<PopulationRecordResponse?> CreateAsync(int villageId, CreatePopulationRecordRequest request);
    Task<PopulationRecordResponse?> UpdateAsync(int villageId, int id, UpdatePopulationRecordRequest request);
    Task<bool> DeleteAsync(int villageId, int id);
}
