
using Qaryati.Contracts.DTO.Requests.Facilities;
using Qaryati.Contracts.DTO.Responses.Facilities;
using Qaryati.Domain.Facilities;

using ContractFacilityType = Qaryati.Contracts.Enums.Facilities.FacilityType;
using DomainFacilityType = Qaryati.Domain.Enums.FacilityType;

namespace Qaryati.Application.Facilities.Mappers;

public class PublicFacilityMapper
{
    public PublicFacilityResponse ToResponse(PublicFacility facility)
    {
        return new PublicFacilityResponse
        {
            Id = facility.Id,
            VillageId = facility.VillageId,
            Name = facility.Name,
            Description = facility.Description,
            Type = (ContractFacilityType)facility.Type,
            LocationDescription = facility.LocationDescription,
            Latitude = facility.Latitude,
            Longitude = facility.Longitude
        };
    }

    public PublicFacility ToEntity(
        int villageId,
        CreatePublicFacilityRequest request)
    {
        return new PublicFacility(
            villageId,
            request.Name,
            (DomainFacilityType)request.Type!.Value,
            request.Description,
            request.LocationDescription,
            request.Latitude,
            request.Longitude
        );
    }

    public void UpdateEntity(
        PublicFacility facility,
        UpdatePublicFacilityRequest request)
    {
        facility.Update(
            request.Name,
            (DomainFacilityType)request.Type!.Value,
            request.Description,
            request.LocationDescription,
            request.Latitude,
            request.Longitude
        );
    }

}
