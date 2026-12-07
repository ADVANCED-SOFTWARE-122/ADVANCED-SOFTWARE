
using Qaryati.Contracts.DTO.Responses.Villages;
using Qaryati.Domain.Villages;

namespace Qaryati.Application.Mappers;

public static class VillageMapper
{
    public static VillageResponse ToResponse(Village village)
    {
        return new VillageResponse
        {
            Id = village.Id,
            Name = village.Name,
            Slug = village.Slug,
            Governorate = village.Governorate,
            Description = village.Description,
            CreatedAtUtc = village.CreatedAtUtc,
            UpdatedAtUtc = village.UpdatedAtUtc
        };
    }
}
