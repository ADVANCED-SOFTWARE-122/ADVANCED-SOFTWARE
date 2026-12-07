namespace Qaryati.Infrastructure.GoogleMaps.Configuration;

public class GoogleMapsOptions
{
    public const string SectionName = "GoogleMaps";
    public string ApiKey { get; set; } = string.Empty;
    public string RoutesApiUrl { get; set; } = "https://routes.googleapis.com/directions/v2:computeRoutes";
}
