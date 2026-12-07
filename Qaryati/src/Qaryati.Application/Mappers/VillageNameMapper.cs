
using Qaryati.Contracts.DTO.Requests.VillageNames;
using Qaryati.Contracts.DTO.Responses.VillageNames;
using Qaryati.Contracts.Enums.Villages;
using Qaryati.Domain.Villages;

namespace Qaryati.Application.Villages.Mappers;

public static class VillageNameMapper
{
    public static VillageNameResponse ToResponse(VillageName entity)
    {
        return new VillageNameResponse
        {
            Id = entity.Id,
            VillageId = entity.VillageId,
            Name = entity.Name,
            Language = entity.Language,
            Type = (VillageNameType)entity.Type,
            SourceId = entity.SourceId
        };
    }

    public static VillageName ToEntity(CreateVillageNameRequest request)
    {
        return new VillageName
        {
            Name = request.Name,
            Language = request.Language,
            Type = (Qaryati.Domain.Enums.VillageNameType)request.Type,
            SourceId = request.SourceId
        };
    }

    public static void UpdateEntity(VillageName entity, UpdateVillageNameRequest request)
    {
        entity.Name = request.Name;
        entity.Language = request.Language;
        entity.Type = (Qaryati.Domain.Enums.VillageNameType)request.Type;
        entity.SourceId = request.SourceId;
    }
}
