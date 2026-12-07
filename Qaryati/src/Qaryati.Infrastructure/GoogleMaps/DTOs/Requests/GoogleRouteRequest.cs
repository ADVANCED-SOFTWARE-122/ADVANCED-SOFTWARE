using System.Text.Json.Serialization;

namespace Qaryati.Infrastructure.GoogleMaps.DTOs.Requests;

public class GoogleRouteRequest
{
    [JsonPropertyName("origin")]
    public GoogleWaypoint Origin { get; set; } = new();

    [JsonPropertyName("destination")]
    public GoogleWaypoint Destination { get; set; } = new();

    [JsonPropertyName("travelMode")]
    public string TravelMode { get; set; } = "DRIVE";

    [JsonPropertyName("routingPreference")]
    public string RoutingPreference { get; set; } = "TRAFFIC_AWARE";

    [JsonPropertyName("computeAlternativeRoutes")]
    public bool ComputeAlternativeRoutes { get; set; }
}

public class GoogleWaypoint
{
    [JsonPropertyName("location")]
    public GoogleLocation Location { get; set; } = new();
}

public class GoogleLocation
{
    [JsonPropertyName("latLng")]
    public GoogleLatLng LatLng { get; set; } = new();
}

public class GoogleLatLng
{
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }
}
