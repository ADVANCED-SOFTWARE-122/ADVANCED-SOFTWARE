using Qaryati.Infrastructure.GoogleMaps.DTOs.Requests;
using Qaryati.Infrastructure.GoogleMaps.DTOs.Responses;

namespace Qaryati.Infrastructure.GoogleMaps.Clients;

public interface IGoogleRoutesClient
{
    Task<GoogleRouteResponse> ComputeRouteAsync(GoogleRouteRequest request);
}
