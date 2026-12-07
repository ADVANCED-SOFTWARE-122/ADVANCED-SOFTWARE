
using Qaryati.Contracts.DTO.Requests.History;
using Qaryati.Contracts.DTO.Responses.History;

namespace Qaryati.Application.History.Interfaces;

public interface IHistoricalEventService
{
    Task<List<HistoricalEventResponse>> GetByVillageAsync(int villageId);
    Task<HistoricalEventResponse?> GetByIdAsync(int villageId, int id);
    Task<HistoricalEventResponse?> CreateAsync(int villageId, CreateHistoricalEventRequest request);
    Task<HistoricalEventResponse?> UpdateAsync(int villageId, int id, UpdateHistoricalEventRequest request);
    Task<bool> DeleteAsync(int villageId, int id);
}
