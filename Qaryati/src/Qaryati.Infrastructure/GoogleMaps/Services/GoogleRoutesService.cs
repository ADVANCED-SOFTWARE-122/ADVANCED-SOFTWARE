using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Responses.Geography;
using Qaryati.Infrastructure.GoogleMaps.Clients;
using Qaryati.Infrastructure.GoogleMaps.DTOs.Requests;
using Qaryati.Infrastructure.GoogleMaps.Mappers;

namespace Qaryati.Infrastructure.GoogleMaps.Services;

public class GoogleRoutesService : IVillageRouteService
{
    private readonly IGoogleRoutesClient _googleRoutesClient;

    public GoogleRoutesService(IGoogleRoutesClient googleRoutesClient)
    {
        _googleRoutesClient = googleRoutesClient;
    }

    public async Task<VillageRouteResponse> CalculateAsync(double originLatitude, double originLongitude, double destinationLatitude, double destinationLongitude)
    {
        var request = new GoogleRouteRequest
        {
            Origin = new GoogleWaypoint
            {
                Location = new GoogleLocation
                {
                    LatLng = new GoogleLatLng
                    {
                        Latitude = originLatitude,
                        Longitude = originLongitude
                    }
                }
            },
            Destination = new GoogleWaypoint
            {
                Location = new GoogleLocation
                {
                    LatLng = new GoogleLatLng
                    {
                        Latitude = destinationLatitude,
                        Longitude = destinationLongitude
                    }
                }
            }
        };

        var googleResponse = await _googleRoutesClient.ComputeRouteAsync(request);
        return GoogleRouteMapper.ToResponse(googleResponse);
    }
}
