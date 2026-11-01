
using Qaryati.Contracts.DTO.Requests.Villages;
using Qaryati.Contracts.DTO.Responses.Common;
using Qaryati.Contracts.DTO.Responses.Villages;

namespace Qaryati.Application.Services.Interfaces;

public interface IVillageService
{
    Task<PagedResponse<VillageResponse>> GetAllAsync(VillageQueryRequest request);
    Task<VillageResponse?> GetByIdAsync(int id);
    Task<VillageResponse> CreateAsync(CreateVillageRequest request);
    Task<VillageResponse?> UpdateAsync(int id, UpdateVillageRequest request);
    Task<bool> DeleteAsync(int id);
}
