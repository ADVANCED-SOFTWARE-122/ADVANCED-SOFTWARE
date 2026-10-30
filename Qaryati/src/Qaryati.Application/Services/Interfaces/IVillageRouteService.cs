using Qaryati.Contracts.DTO.Responses.Geography;

namespace Qaryati.Application.Services.Interfaces;

public interface IVillageRouteService{   
     Task<VillageRouteResponse> CalculateAsync(double originLatitude,double originLongitude,double destinationLatitude, double destinationLongitude);
}
