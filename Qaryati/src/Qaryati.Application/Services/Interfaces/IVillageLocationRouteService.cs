using Qaryati.Contracts.DTO.Responses.Geography;

namespace Qaryati.Application.Services.Interfaces;

public interface IVillageLocationRouteService
{
    Task<VillageRouteResponse?> CalculateAsync(int villageId, int locationId, double originLatitude, double originLongitude);
}
