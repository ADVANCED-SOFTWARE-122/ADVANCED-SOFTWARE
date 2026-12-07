using System.Globalization;
using Qaryati.Contracts.DTO.Responses.Geography;
using Qaryati.Infrastructure.GoogleMaps.DTOs.Responses;

namespace Qaryati.Infrastructure.GoogleMaps.Mappers;

public static class GoogleRouteMapper
{
    public static VillageRouteResponse ToResponse(GoogleRouteResponse googleResponse)
    {
        ArgumentNullException.ThrowIfNull(googleResponse);
        if (googleResponse.Routes.Count == 0) throw new InvalidOperationException("Google Routes API did not return a route.");
        var route = googleResponse.Routes[0];
        if (string.IsNullOrWhiteSpace(route.Duration) || !route.Duration.EndsWith('s'))
        {
            throw new InvalidOperationException("Google Routes API returned an invalid duration.");
        }

        if (!double.TryParse(route.Duration[..^1], NumberStyles.Float, CultureInfo.InvariantCulture, out var durationSeconds))
        {
            throw new InvalidOperationException("Google Routes API returned an invalid duration.");
        }

        return new VillageRouteResponse
        {
            DistanceMeters = route.DistanceMeters,
            DurationSeconds = durationSeconds
        };
    }
}
