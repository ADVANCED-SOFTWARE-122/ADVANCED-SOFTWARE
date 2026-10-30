using System.Text.Json.Serialization;

namespace Qaryati.Infrastructure.GoogleMaps.DTOs.Responses;

public class GoogleRouteResponse
{
    [JsonPropertyName("routes")]
    public List<GoogleRoute> Routes { get; set; } = [];
}

public class GoogleRoute
{
    [JsonPropertyName("distanceMeters")]
    public int DistanceMeters { get; set; }

    [JsonPropertyName("duration")]
    public string Duration { get; set; } = string.Empty;
}
