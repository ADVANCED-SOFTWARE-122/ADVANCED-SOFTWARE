
using Qaryati.Contracts.DTO.Requests.Heritage;
using Qaryati.Contracts.DTO.Responses.Heritage;
using Qaryati.Domain.Heritage;

namespace Qaryati.Application.Heritage.Mappers;

public class HeritageSiteMapper
{
    public HeritageSiteResponse ToResponse(HeritageSite site)
    {
        return new HeritageSiteResponse
        {
            Id = site.Id,
            VillageId = site.VillageId,
            Name = site.Name,
            Description = site.Description,
            Type = (HeritageSiteType)site.Type,
            Latitude = site.Latitude,
            Longitude = site.Longitude
        };
    }
    public HeritageSite ToEntity(
        int villageId,
        CreateHeritageSiteRequest request)
    {
        return new HeritageSite
        {
            VillageId = villageId,
            Name = request.Name,
            Description = request.Description,
            Type = (Domain.Enums.HeritageSiteType)request.Type,
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };
    }

    public void UpdateEntity(
        HeritageSite site,
        UpdateHeritageSiteRequest request)
    {
        site.Name = request.Name;
        site.Description = request.Description;
        site.Type = (Domain.Enums.HeritageSiteType)request.Type;
        site.Latitude = request.Latitude;
        site.Longitude = request.Longitude;
    }
}
