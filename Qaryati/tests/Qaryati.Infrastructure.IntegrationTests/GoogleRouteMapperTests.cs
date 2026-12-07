using Qaryati.Infrastructure.GoogleMaps.DTOs.Responses;
using Qaryati.Infrastructure.GoogleMaps.Mappers;

namespace Qaryati.Infrastructure.IntegrationTests;

public class GoogleRouteMapperTests
{
    [Fact]
    public void ToResponse_ValidRoute_MapsFields()
    {
        var response = new GoogleRouteResponse
        {
            Routes = [new GoogleRoute { DistanceMeters = 500, Duration = "120s" }]
        };

        var result = GoogleRouteMapper.ToResponse(response);

        Assert.Equal(500, result.DistanceMeters);
        Assert.Equal(120, result.DurationSeconds);
    }

    [Fact]
    public void ToResponse_NoRoutes_Throws()
    {
        var response = new GoogleRouteResponse { Routes = [] };

        Assert.Throws<InvalidOperationException>(() => GoogleRouteMapper.ToResponse(response));
    }

    [Fact]
    public void ToResponse_InvalidDuration_Throws()
    {
        var response = new GoogleRouteResponse
        {
            Routes = [new GoogleRoute { DistanceMeters = 1, Duration = "bad" }]
        };

        Assert.Throws<InvalidOperationException>(() => GoogleRouteMapper.ToResponse(response));
    }
}
