using Qaryati.Contracts.DTO.Requests.Geography;
using Qaryati.Contracts.DTO.Responses.Geography;
using Qaryati.Domain.Geography;

namespace Qaryati.Application.Mappers;

public static class VillageLocationMapper
{
    public static VillageLocationResponse ToResponse(VillageLocation location)
    {
        return new VillageLocationResponse
        {
            Id = location.Id,
            VillageId = location.VillageId,
            Latitude = location.Latitude,
            Longitude = location.Longitude,
            Description = location.Description,
            Elevation = location.Elevation,
            Area = location.Area
        };
    }

    public static VillageLocation ToEntity(CreateVillageLocationRequest request, int villageId)
    {
        return new VillageLocation
        {
            VillageId = villageId,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Description = request.Description,
            Elevation = request.Elevation,
            Area = request.Area
        };
    }

    public static void UpdateEntity(VillageLocation location, UpdateVillageLocationRequest request)
    {
        location.Latitude = request.Latitude;
        location.Longitude = request.Longitude;
        location.Description = request.Description;
        location.Elevation = request.Elevation;
        location.Area = request.Area;
    }
}
