using System.Net;
using System.Net.Http.Json;
using Qaryati.Contracts.DTO.Requests.Geography;
using Qaryati.Contracts.DTO.Responses.Geography;
using Qaryati.Infrastructure.GoogleMaps.Exceptions;
using Qaryati.TestCommon;
using Xunit;

namespace Qaryati.Api.IntegrationTests;

[Collection("api")]
public class VillageLocationsAndRouteTests : IntegrationTest
{
    private readonly HttpClient _anonymous;

    public VillageLocationsAndRouteTests(QaryatiApiFactory factory) : base(factory)
    {
        _anonymous = factory.CreateClient();
    }

    private async Task<(HttpClient Client, int VillageId, int LocationId)> SetupAsync()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);
        var location = await (await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/locations",
            new CreateVillageLocationRequest { Latitude = 32.55, Longitude = 35.85, Description = "center", Elevation = 620, Area = 2.5 }))
            .Content.ReadFromJsonAsync<VillageLocationResponse>();
        return (editor.Client, village.Id, location!.Id);
    }

    [Fact]
    public async Task Create_Returns201WithComputedMapsUrl()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);

        var response = await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/locations",
            new CreateVillageLocationRequest { Latitude = 31.5, Longitude = 35.5, Description = "spring", Elevation = -200, Area = 0.4 });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<VillageLocationResponse>();
        Assert.Equal(31.5, body!.Latitude);
        Assert.Equal(-200, body.Elevation);
        Assert.Contains($"query={31.5},{35.5}", body.GoogleMapsUrl);
    }

    [Fact]
    public async Task Create_LatitudeWithoutLongitude_Returns400()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);

        var response = await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/locations",
            new CreateVillageLocationRequest { Latitude = 31.5 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_ForUnknownVillage_Returns404WithMessage()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");

        var response = await editor.Client.PostAsJsonAsync("/api/v1/villages/654321/locations",
            new CreateVillageLocationRequest { Latitude = 31.5, Longitude = 35.5 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("was not found", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task List_ForUnknownVillage_Returns404WithMessage()
    {
        var response = await _anonymous.GetAsync("/api/v1/villages/654321/locations");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("was not found", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task GetById_LocationOfAnotherVillage_Returns404()
    {
        var (client, villageId, locationId) = await SetupAsync();
        var other = await TestData.CreateVillageAsync(client);

        var response = await client.GetAsync($"/api/v1/villages/{other.Id}/locations/{locationId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesCoordinatesAndDescription()
    {
        var (client, villageId, locationId) = await SetupAsync();

        var response = await client.PutAsJsonAsync($"/api/v1/villages/{villageId}/locations/{locationId}",
            new UpdateVillageLocationRequest { Latitude = 32.6, Longitude = 35.9, Description = "moved", Area = 3.0 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<VillageLocationResponse>();
        Assert.Equal(32.6, body!.Latitude);
        Assert.Equal("moved", body.Description);
        Assert.Equal(3.0, body.Area);
    }

    [Fact]
    public async Task Delete_RemovesTheLocation()
    {
        var (client, villageId, locationId) = await SetupAsync();

        var delete = await client.DeleteAsync($"/api/v1/villages/{villageId}/locations/{locationId}");
        var get = await client.GetAsync($"/api/v1/villages/{villageId}/locations/{locationId}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task CalculateRoute_ReturnsDistanceAndDuration_FromGoogle()
    {
        var (client, villageId, locationId) = await SetupAsync();
        Factory.RoutesClient.Returns(32100, 2450.5);

        var response = await client.GetAsync(
            $"/api/v1/villages/{villageId}/locations/{locationId}/route?OriginLatitude=31.9&OriginLongitude=35.9");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<VillageRouteResponse>();
        Assert.Equal(32100, body!.DistanceMeters);
        Assert.Equal(2450.5, body.DurationSeconds);

        Assert.Equal(31.9, Factory.RoutesClient.LastRequest!.Origin.Location.LatLng.Latitude);
        Assert.Equal(32.55, Factory.RoutesClient.LastRequest.Destination.Location.LatLng.Latitude);
    }

    [Theory]
    [InlineData(91, 35)]
    [InlineData(-91, 35)]
    [InlineData(31, 181)]
    [InlineData(31, -181)]
    [InlineData(5000, 5000)]
    public async Task CalculateRoute_OriginOutOfRange_Returns400(double latitude, double longitude)
    {
        var (client, villageId, locationId) = await SetupAsync();

        var response = await client.GetAsync(
            $"/api/v1/villages/{villageId}/locations/{locationId}/route?OriginLatitude={latitude}&OriginLongitude={longitude}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task CalculateRoute_LocationWithoutCoordinates_Returns400()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);
        var location = await (await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/locations",
            new CreateVillageLocationRequest { Description = "no coordinates here" }))
            .Content.ReadFromJsonAsync<VillageLocationResponse>();

        var response = await editor.Client.GetAsync(
            $"/api/v1/villages/{village.Id}/locations/{location!.Id}/route?OriginLatitude=31.9&OriginLongitude=35.9");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CalculateRoute_GoogleTimeout_Returns504()
    {
        var (client, villageId, locationId) = await SetupAsync();
        Factory.RoutesClient.Throws(new GoogleRoutesTimeoutException(new TimeoutException()));

        var response = await client.GetAsync(
            $"/api/v1/villages/{villageId}/locations/{locationId}/route?OriginLatitude=31.9&OriginLongitude=35.9");

        Assert.Equal(HttpStatusCode.GatewayTimeout, response.StatusCode);
    }

    [Fact]
    public async Task CalculateRoute_GoogleUnavailable_Returns503()
    {
        var (client, villageId, locationId) = await SetupAsync();
        Factory.RoutesClient.Throws(new GoogleRoutesUnavailableException(new HttpRequestException("down")));

        var response = await client.GetAsync(
            $"/api/v1/villages/{villageId}/locations/{locationId}/route?OriginLatitude=31.9&OriginLongitude=35.9");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task CalculateRoute_GoogleApiError_Returns502()
    {
        var (client, villageId, locationId) = await SetupAsync();
        Factory.RoutesClient.Throws(new GoogleRoutesApiException(HttpStatusCode.TooManyRequests));

        var response = await client.GetAsync(
            $"/api/v1/villages/{villageId}/locations/{locationId}/route?OriginLatitude=31.9&OriginLongitude=35.9");

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
    }

    [Fact]
    public async Task CalculateRoute_GoogleReturnsNoRoutes_Returns500Problem()
    {
        var (client, villageId, locationId) = await SetupAsync();
        Factory.RoutesClient.ReturnsNoRoutes();

        var response = await client.GetAsync(
            $"/api/v1/villages/{villageId}/locations/{locationId}/route?OriginLatitude=31.9&OriginLongitude=35.9");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
    }
}
