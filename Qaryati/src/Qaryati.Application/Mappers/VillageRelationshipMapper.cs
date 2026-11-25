
using Qaryati.Contracts.DTO.Requests.VillageRelationships;
using Qaryati.Contracts.DTO.Responses.VillageRelationships;
using Qaryati.Domain.Villages;
using ContractType = Qaryati.Contracts.Enums.VillageRelationshipType;
using DomainType = Qaryati.Domain.Enums.VillageRelationshipType;

namespace Qaryati.Application.Villages.Mappers;

public class VillageRelationshipMapper
{
    public VillageRelationshipResponse ToResponse(VillageRelationship relationship)
    {
        return new VillageRelationshipResponse
        {
            Id = relationship.Id,
            VillageId = relationship.VillageId,
            RelatedVillageId = relationship.RelatedVillageId,
            RelatedVillageName = relationship.RelatedVillage?.Name ?? string.Empty,
            Type = (ContractType)relationship.Type
        };
    }

    public VillageRelationship ToEntity(int villageId, CreateVillageRelationshipRequest request)
    {
        return new VillageRelationship
        {
            VillageId = villageId,
            RelatedVillageId = request.RelatedVillageId,
            Type = (DomainType)request.Type
        };
    }

    public void UpdateEntity(VillageRelationship relationship, UpdateVillageRelationshipRequest request)
    {
        relationship.RelatedVillageId = request.RelatedVillageId;
        relationship.Type = (DomainType)request.Type;
    }
}
