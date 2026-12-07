
using Qaryati.Contracts.DTO.Requests.Facilities;
using Qaryati.Contracts.DTO.Responses.Facilities;

namespace Qaryati.Application.Facilities.Interfaces;

public interface IPublicFacilityService
{
    Task<List<PublicFacilityResponse>> GetByVillageAsync(int villageId);

    Task<PublicFacilityResponse> GetByIdAsync(int villageId, int id);

    Task<PublicFacilityResponse> CreateAsync(
        int villageId,
        CreatePublicFacilityRequest request);

    Task<PublicFacilityResponse> UpdateAsync(
        int villageId,
        int id,
        UpdatePublicFacilityRequest request);

    Task DeleteAsync(int villageId, int id);
}
