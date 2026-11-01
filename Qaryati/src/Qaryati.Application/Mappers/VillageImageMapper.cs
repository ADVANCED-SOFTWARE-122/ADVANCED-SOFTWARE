using Qaryati.Contracts.DTO.Responses.VillageImages;
using Qaryati.Domain.Villages;

namespace Qaryati.Application.Villages.Mappers;

public static class VillageImageMapper
{
    public static VillageImageResponse ToResponse(VillageImage image)
    {
        return new VillageImageResponse
        {
            Id = image.Id,
            VillageId = image.VillageId,
            Title = image.Title,
            Description = image.Description,
            ContentType = image.ContentType,
            FileSize = image.FileSize,
            CreatedAtUtc = image.CreatedAtUtc,
            FileUrl = $"/api/v1/villages/{image.VillageId}/images/{image.Id}/file"
        };
    }
}
