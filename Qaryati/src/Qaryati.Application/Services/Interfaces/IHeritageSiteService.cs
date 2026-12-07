
using Qaryati.Contracts.DTO.Requests.Heritage;
using Qaryati.Contracts.DTO.Responses.Heritage;

namespace Qaryati.Application.Heritage.Interfaces;

public interface IHeritageSiteService
{
    Task<List<HeritageSiteResponse>> GetByVillageAsync(int villageId);
    Task<HeritageSiteResponse> GetByIdAsync(int villageId, int id);
    Task<HeritageSiteResponse> CreateAsync(int villageId, CreateHeritageSiteRequest request);
    Task<HeritageSiteResponse> UpdateAsync(int villageId, int id, UpdateHeritageSiteRequest request);
    Task DeleteAsync(int villageId, int id);
}
