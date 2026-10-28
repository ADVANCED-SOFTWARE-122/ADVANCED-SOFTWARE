
using Qaryati.Contracts.DTO.Requests.Sources;
using Qaryati.Contracts.DTO.Responses.Sources;

namespace Qaryati.Application.Services.Interfaces;

public interface IInformationSourceService
{
    Task<List<InformationSourceResponse>> GetAllAsync();
    Task<InformationSourceResponse?> GetByIdAsync(int id);
    Task<InformationSourceResponse> CreateAsync(CreateInformationSourceRequest request);
    Task<InformationSourceResponse?> UpdateAsync(int id, UpdateInformationSourceRequest request);
    Task<bool> DeleteAsync(int id);
}
