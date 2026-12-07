using Moq;
using Qaryati.Infrastructure.GoogleMaps.Clients;
using Qaryati.Infrastructure.GoogleMaps.DTOs.Requests;
using Qaryati.Infrastructure.GoogleMaps.DTOs.Responses;
using Qaryati.Infrastructure.GoogleMaps.Services;

namespace Qaryati.Infrastructure.IntegrationTests;

public class GoogleRoutesServiceTests
{
    [Fact]
    public async Task CalculateAsync_MapsRequestAndResponse()
    {
        var client = new Mock<IGoogleRoutesClient>();
        GoogleRouteRequest? captured = null;
        client.Setup(c => c.ComputeRouteAsync(It.IsAny<GoogleRouteRequest>()))
            .Callback<GoogleRouteRequest>(r => captured = r)
            .ReturnsAsync(new GoogleRouteResponse { Routes = [new GoogleRoute { DistanceMeters = 1234, Duration = "456.5s" }] });

        var service = new GoogleRoutesService(client.Object);

        var result = await service.CalculateAsync(32.1, 35.2, 32.3, 35.4);

        Assert.NotNull(captured);
        Assert.Equal(32.1, captured!.Origin.Location.LatLng.Latitude);
        Assert.Equal(35.2, captured.Origin.Location.LatLng.Longitude);
        Assert.Equal(32.3, captured.Destination.Location.LatLng.Latitude);
        Assert.Equal(35.4, captured.Destination.Location.LatLng.Longitude);
        Assert.Equal(1234, result.DistanceMeters);
        Assert.Equal(456.5, result.DurationSeconds);
    }
}
