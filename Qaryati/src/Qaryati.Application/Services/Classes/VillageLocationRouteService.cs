using FluentValidation;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Responses.Geography;

namespace Qaryati.Application.Services.Classes;

public class VillageLocationRouteService(IVillageLocationRepository locationRepository, IVillageRouteService villageRouteService) : IVillageLocationRouteService
{
    public async Task<VillageRouteResponse?> CalculateAsync(int villageId, int locationId, double originLatitude, double originLongitude)
    {
        var location = await locationRepository.GetByIdAsync(villageId, locationId);
        if (location is null)
        {
            return null;
        }

        if (!location.Latitude.HasValue ||
            !location.Longitude.HasValue)
        {
            throw new ValidationException("The selected village location does not have coordinates.");
        }

        return await villageRouteService.CalculateAsync(originLatitude, originLongitude, location.Latitude.Value, location.Longitude.Value);
    }
}
