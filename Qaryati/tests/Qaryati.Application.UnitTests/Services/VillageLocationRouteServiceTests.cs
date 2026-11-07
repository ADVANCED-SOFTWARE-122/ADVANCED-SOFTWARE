
using Moq;
using Xunit;
using FluentValidation;
using Qaryati.Domain.Geography;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Application.Services.Classes;
using Qaryati.Contracts.DTO.Responses.Geography;

namespace Qaryati.Application.UnitTests.Services;

public class VillageLocationRouteServiceTests
{
    private readonly Mock<IVillageLocationRepository> _location = new();
    private readonly Mock<IVillageRouteService> _route = new();

    private VillageLocationRouteService Create()
    {
        return new VillageLocationRouteService(_location.Object, _route.Object);
    }

    [Fact]
    public async Task NoLocation_ReturnsNull()
    {
        _location.Setup(x => x.GetByIdAsync(1, 2)).ReturnsAsync((VillageLocation?)null);

        var result = await Create().CalculateAsync(1, 2, 31.95, 35.91);

        Assert.Null(result);

        _location.Verify(x => x.GetByIdAsync(1, 2), Times.Once);
        _route.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task NoLatitude_ThrowsError()
    {
        _location.Setup(x => x.GetByIdAsync(1, 2)).ReturnsAsync(new VillageLocation
        {
            Longitude = 35.26
        });

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => Create().CalculateAsync(1, 2, 31.95, 35.91)
        );

        Assert.Equal("The selected village location does not have coordinates.", exception.Message);

        _location.Verify(x => x.GetByIdAsync(1, 2), Times.Once);
        _route.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task NoLongitude_ThrowsError()
    {
        _location.Setup(x => x.GetByIdAsync(1, 2)).ReturnsAsync(new VillageLocation
        {
            Latitude = 32.22
        });

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => Create().CalculateAsync(1, 2, 31.95, 35.91)
        );

        Assert.Equal("The selected village location does not have coordinates.", exception.Message);

        _location.Verify(x => x.GetByIdAsync(1, 2), Times.Once);
        _route.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task NoCoordinates_ThrowsError()
    {
        _location.Setup(x => x.GetByIdAsync(1, 2)).ReturnsAsync(new VillageLocation
        {
            Latitude = null,
            Longitude = null
        });

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => Create().CalculateAsync(1, 2, 31.95, 35.91)
        );

        Assert.Equal("The selected village location does not have coordinates.", exception.Message);

        _location.Verify(x => x.GetByIdAsync(1, 2), Times.Once);
        _route.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task HasLocation_ReturnsRoute()
    {
        var expected = new VillageRouteResponse
        {
            DistanceMeters = 15000,
            DurationSeconds = 1200
        };

        _location.Setup(x => x.GetByIdAsync(1, 2)).ReturnsAsync(new VillageLocation
        {
            Latitude = 32.22,
            Longitude = 35.26
        });

        _route.Setup(x => x.CalculateAsync(31.95, 35.91, 32.22, 35.26))
            .ReturnsAsync(expected);

        var result = await Create().CalculateAsync(1, 2, 31.95, 35.91);

        Assert.NotNull(result);
        Assert.Same(expected, result);

        _location.Verify(x => x.GetByIdAsync(1, 2), Times.Once);
        _route.Verify(x => x.CalculateAsync(31.95, 35.91, 32.22, 35.26), Times.Once);
    }
}
