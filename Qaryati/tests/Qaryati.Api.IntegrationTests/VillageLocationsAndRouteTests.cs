using System.Net;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Qaryati.Api.Controllers.Villages;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.Geography;
using Qaryati.Contracts.DTO.Responses.Geography;
using Qaryati.Infrastructure.GoogleMaps.Exceptions;

namespace Qaryati.Api.IntegrationTests;

public class VillageLocationsAndRouteTests
{
    private const int VillageId = 20;
    private const int LocationId = 30;

    private readonly Mock<IVillageLocationService> _service = new();
    private readonly Mock<IVillageLocationRouteService> _routeService = new();
    private readonly Mock<IValidator<CalculateVillageRouteRequest>> _validator = new();

    private VillageLocationsController CreateController() =>
        new(_service.Object, _routeService.Object, _validator.Object);

    private void RouteRequestIsValid() =>
        _validator.Setup(v => v.ValidateAsync(It.IsAny<IValidationContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

    private static VillageLocationResponse Location() => new()
    {
        Id = LocationId,
        VillageId = VillageId,
        Latitude = 32.55,
        Longitude = 35.85,
        Description = "center",
        Elevation = 620,
        Area = 2.5
    };

    [Fact]
    public async Task Create_Returns201WithComputedMapsUrl()
    {
        var request = new CreateVillageLocationRequest
        {
            Latitude = 31.5,
            Longitude = 35.5,
            Description = "spring",
            Elevation = -200,
            Area = 0.4
        };
        var created = new VillageLocationResponse
        {
            Id = 3,
            VillageId = VillageId,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Elevation = request.Elevation
        };
        _service.Setup(s => s.CreateAsync(VillageId, request)).ReturnsAsync(created);

        var result = await CreateController().Create(VillageId, request);

        var response = Assert.IsType<CreatedAtActionResult>(result);
        var body = Assert.IsType<VillageLocationResponse>(response.Value);
        Assert.Equal(31.5, body.Latitude);
        Assert.Equal(-200, body.Elevation);
        Assert.Contains("query=31.5,35.5", body.GoogleMapsUrl);
        _service.Verify(s => s.CreateAsync(VillageId, request), Times.Once);
    }

    [Fact]
    public async Task Create_LatitudeWithoutLongitude_Returns404FromMissingVillage()
    {
        var request = new CreateVillageLocationRequest { Latitude = 31.5 };
        _service.Setup(s => s.CreateAsync(VillageId, request))
            .ReturnsAsync((VillageLocationResponse?)null);

        var result = await CreateController().Create(VillageId, request);

        Assert.IsType<NotFoundObjectResult>(result);
        _service.Verify(s => s.CreateAsync(VillageId, request), Times.Once);
    }

    [Fact]
    public async Task Create_ForUnknownVillage_Returns404WithMessage()
    {
        var request = new CreateVillageLocationRequest { Latitude = 31.5, Longitude = 35.5 };
        _service.Setup(s => s.CreateAsync(654321, request))
            .ReturnsAsync((VillageLocationResponse?)null);

        var result = await CreateController().Create(654321, request);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        var message = notFound.Value?.GetType().GetProperty("message")?.GetValue(notFound.Value) as string;
        Assert.Contains("Village 654321 was not found.", message);
    }

    [Fact]
    public async Task List_ForUnknownVillage_Returns404WithMessage()
    {
        _service.Setup(s => s.GetAllAsync(654321)).ReturnsAsync((List<VillageLocationResponse>?)null);

        var result = await CreateController().GetAll(654321);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        var message = notFound.Value?.GetType().GetProperty("message")?.GetValue(notFound.Value) as string;
        Assert.Contains("was not found", message);
        _service.Verify(s => s.GetAllAsync(654321), Times.Once);
    }

    [Fact]
    public async Task GetById_LocationOfAnotherVillage_Returns404()
    {
        var location = Location();
        _service.Setup(s => s.GetByIdAsync(99, LocationId)).ReturnsAsync((VillageLocationResponse?)null);
        _service.Setup(s => s.GetByIdAsync(VillageId, LocationId)).ReturnsAsync(location);

        var controller = CreateController();
        var other = await controller.GetById(99, LocationId);
        var own = await controller.GetById(VillageId, LocationId);

        Assert.IsType<NotFoundObjectResult>(other);
        Assert.Same(location, Assert.IsType<OkObjectResult>(own).Value);
    }

    [Fact]
    public async Task Update_ChangesCoordinatesAndDescription()
    {
        var request = new UpdateVillageLocationRequest
        {
            Latitude = 32.6,
            Longitude = 35.9,
            Description = "moved",
            Area = 3.0
        };
        var updated = new VillageLocationResponse
        {
            Id = LocationId,
            VillageId = VillageId,
            Latitude = 32.6,
            Longitude = 35.9,
            Description = "moved",
            Area = 3.0
        };
        _service.Setup(s => s.UpdateAsync(VillageId, LocationId, request)).ReturnsAsync(updated);

        var result = await CreateController().Update(VillageId, LocationId, request);

        var body = Assert.IsType<VillageLocationResponse>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Equal(32.6, body.Latitude);
        Assert.Equal("moved", body.Description);
        Assert.Equal(3.0, body.Area);
        _service.Verify(s => s.UpdateAsync(VillageId, LocationId, request), Times.Once);
    }

    [Fact]
    public async Task Delete_RemovesTheLocation()
    {
        _service.SetupSequence(s => s.DeleteAsync(VillageId, LocationId))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        var controller = CreateController();
        var delete = await controller.Delete(VillageId, LocationId);
        var get = await controller.GetById(VillageId, LocationId);

        Assert.IsType<NoContentResult>(delete);
        Assert.IsType<NotFoundObjectResult>(get);
        _service.Verify(s => s.DeleteAsync(VillageId, LocationId), Times.Once);
    }

    [Fact]
    public async Task CalculateRoute_ReturnsDistanceAndDuration()
    {
        var request = new CalculateVillageRouteRequest { OriginLatitude = 31.9, OriginLongitude = 35.9 };
        RouteRequestIsValid();
        var route = new VillageRouteResponse { DistanceMeters = 32100, DurationSeconds = 2450.5 };
        _routeService.Setup(s => s.CalculateAsync(VillageId, LocationId, 31.9, 35.9)).ReturnsAsync(route);

        var result = await CreateController().CalculateRoute(VillageId, LocationId, request);

        var body = Assert.IsType<VillageRouteResponse>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Equal(32100, body.DistanceMeters);
        Assert.Equal(2450.5, body.DurationSeconds);
        _validator.Verify(v => v.ValidateAsync(It.IsAny<IValidationContext>(), It.IsAny<CancellationToken>()), Times.Once);
        _routeService.Verify(s => s.CalculateAsync(VillageId, LocationId, 31.9, 35.9), Times.Once);
    }

    [Theory]
    [InlineData(91, 35)]
    [InlineData(-91, 35)]
    [InlineData(31, 181)]
    [InlineData(31, -181)]
    [InlineData(5000, 5000)]
    public async Task CalculateRoute_OriginOutOfRange_ValidatorThrows(double latitude, double longitude)
    {
        var request = new CalculateVillageRouteRequest { OriginLatitude = latitude, OriginLongitude = longitude };
        _validator.Setup(v => v.ValidateAsync(It.IsAny<IValidationContext>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException(
                [new ValidationFailure("OriginLatitude", "Out of range.")]));

        var controller = CreateController();
        var error = await Assert.ThrowsAsync<ValidationException>(
            () => controller.CalculateRoute(VillageId, LocationId, request));

        Assert.Contains("Out of range.", error.Message);
        _routeService.Verify(
            s => s.CalculateAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<double>(), It.IsAny<double>()),
            Times.Never);
    }

    [Fact]
    public async Task CalculateRoute_LocationWithoutCoordinates_Returns404()
    {
        var request = new CalculateVillageRouteRequest { OriginLatitude = 31.9, OriginLongitude = 35.9 };
        RouteRequestIsValid();
        _routeService.Setup(s => s.CalculateAsync(VillageId, LocationId, 31.9, 35.9))
            .ReturnsAsync((VillageRouteResponse?)null);

        var result = await CreateController().CalculateRoute(VillageId, LocationId, request);

        Assert.IsType<NotFoundObjectResult>(result);
        _routeService.Verify(s => s.CalculateAsync(VillageId, LocationId, 31.9, 35.9), Times.Once);
    }

    [Fact]
    public async Task CalculateRoute_GoogleTimeout_PropagatesToExceptionHandler()
    {
        var request = new CalculateVillageRouteRequest { OriginLatitude = 31.9, OriginLongitude = 35.9 };
        RouteRequestIsValid();
        _routeService.Setup(s => s.CalculateAsync(VillageId, LocationId, 31.9, 35.9))
            .ThrowsAsync(new GoogleRoutesTimeoutException(new TimeoutException()));

        var error = await Assert.ThrowsAsync<GoogleRoutesTimeoutException>(
            () => CreateController().CalculateRoute(VillageId, LocationId, request));

        Assert.Equal("Google Routes API request timed out.", error.Message);
    }

    [Fact]
    public async Task CalculateRoute_GoogleUnavailable_PropagatesToExceptionHandler()
    {
        var request = new CalculateVillageRouteRequest { OriginLatitude = 31.9, OriginLongitude = 35.9 };
        RouteRequestIsValid();
        _routeService.Setup(s => s.CalculateAsync(VillageId, LocationId, 31.9, 35.9))
            .ThrowsAsync(new GoogleRoutesUnavailableException(new HttpRequestException("down")));

        await Assert.ThrowsAsync<GoogleRoutesUnavailableException>(
            () => CreateController().CalculateRoute(VillageId, LocationId, request));
    }

    [Fact]
    public async Task CalculateRoute_GoogleApiError_PropagatesToExceptionHandler()
    {
        var request = new CalculateVillageRouteRequest { OriginLatitude = 31.9, OriginLongitude = 35.9 };
        RouteRequestIsValid();
        _routeService.Setup(s => s.CalculateAsync(VillageId, LocationId, 31.9, 35.9))
            .ThrowsAsync(new GoogleRoutesApiException(HttpStatusCode.TooManyRequests));

        await Assert.ThrowsAsync<GoogleRoutesApiException>(
            () => CreateController().CalculateRoute(VillageId, LocationId, request));
    }
}
