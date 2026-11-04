using Moq;
using Xunit;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Application.Services.Classes;

namespace Qaryati.Application.Tests.Services;

using Qaryati.Contracts.DTO.Requests.Geography;
using Qaryati.Domain.Geography;



public class VillageLocationServiceTests
{
    private readonly Mock<IVillageLocationRepository> _repositoryMock;
    private readonly VillageLocationService _service;

    public VillageLocationServiceTests()
    {
        _repositoryMock = new Mock<IVillageLocationRepository>();
        _service = new VillageLocationService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_VillageDoesNotExist_ReturnsNull()
    {

        int villageId = 1;
        _repositoryMock.Setup(r => r.VillageExistsAsync(villageId)).ReturnsAsync(false);

        var result = await _service.GetAllAsync(villageId);

        Assert.Null(result);
        _repositoryMock.Verify(
            r => r.VillageExistsAsync(villageId), Times.Once
        );

        _repositoryMock.Verify(
            r => r.GetAllAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task GetAllAsync_VillageExistsButHasNoLocations_ReturnsEmptyList()
    {
        int villageId = 1;
        _repositoryMock.Setup(r => r.VillageExistsAsync(villageId)).ReturnsAsync(true);
        _repositoryMock.Setup(r => r.GetAllAsync(villageId)).ReturnsAsync([]);

        var result = await _service.GetAllAsync(villageId);

        Assert.NotNull(result);
        Assert.Empty(result);

        _repositoryMock.Verify(
            r => r.VillageExistsAsync(villageId), Times.Once
        );

        _repositoryMock.Verify(
            r => r.GetAllAsync(villageId), Times.Once
        );
    }

    [Fact]
    public async Task GetAllAsync_VillageHasLocations_ReturnsLocations()
    {
        int villageId = 1;
        var locations = new List<VillageLocation>
    {
        new VillageLocation { Id = 1, VillageId = villageId, Latitude = 32.2, Longitude = 35.2 },
        new VillageLocation { Id = 2, VillageId = villageId, Latitude = 32.3, Longitude = 35.3 }
    };

        _repositoryMock.Setup(r => r.VillageExistsAsync(villageId)).ReturnsAsync(true);
        _repositoryMock.Setup(r => r.GetAllAsync(villageId)).ReturnsAsync(locations);

        var result = await _service.GetAllAsync(villageId);

        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].Id);
        Assert.Equal(2, result[1].Id);

        _repositoryMock.Verify(
            r => r.VillageExistsAsync(villageId), Times.Once
        );
        _repositoryMock.Verify(
            r => r.GetAllAsync(villageId), Times.Once
        );
    }

    [Fact]
    public async Task GetByIdAsync_LocationDoesNotExist_ReturnsNull()
    {
        int villageId = 1;
        int id = 1;

        var result = await _service.GetByIdAsync(villageId, id);

        Assert.Null(result);

        _repositoryMock.Verify(
            r => r.GetByIdAsync(villageId, id), Times.Once
        );
    }

    [Fact]
    public async Task GetByIdAsync_LocationExists_ReturnsLocation()
    {
        int villageId = 1;
        int id = 1;

        var location = new VillageLocation
        {
            Id = id,
            VillageId = villageId,
            Latitude = 32.2,
            Longitude = 35.2,
            Description = "Village Center",
            Elevation = 500,
            Area = 100
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(villageId, id)).ReturnsAsync(location);
        var result = await _service.GetByIdAsync(villageId, id);

        Assert.NotNull(result);
        Assert.Equal(location.Id, result.Id);
        Assert.Equal(location.VillageId, result.VillageId);
        Assert.Equal(location.Latitude, result.Latitude);
        Assert.Equal(location.Longitude, result.Longitude);
        Assert.Equal(location.Description, result.Description);
        Assert.Equal(location.Elevation, result.Elevation);
        Assert.Equal(location.Area, result.Area);

        _repositoryMock.Verify(
            r => r.GetByIdAsync(villageId, id), Times.Once
        );
    }

    [Fact]
    public async Task CreateAsync_VillageExists_CreatesLocationSuccessfully()
    {
        int villageId = 1;

        var request = new CreateVillageLocationRequest
        {
            Latitude = 32.2,
            Longitude = 35.2,
            Description = "Village Center",
            Elevation = 500,
            Area = 100
        };

        _repositoryMock.Setup(r => r.VillageExistsAsync(villageId)).ReturnsAsync(true);

        var result = await _service.CreateAsync(villageId, request);

        Assert.NotNull(result);
        Assert.Equal(villageId, result.VillageId);
        Assert.Equal(request.Latitude, result.Latitude);
        Assert.Equal(request.Longitude, result.Longitude);
        Assert.Equal(request.Description, result.Description);
        Assert.Equal(request.Elevation, result.Elevation);
        Assert.Equal(request.Area, result.Area);

        _repositoryMock.Verify(
            r => r.VillageExistsAsync(villageId), Times.Once
        );

        _repositoryMock.Verify(
            r => r.AddAsync(It.Is<VillageLocation>(l =>
                l.VillageId == villageId &&
                l.Latitude == request.Latitude &&
                l.Longitude == request.Longitude &&
                l.Description == request.Description &&
                l.Elevation == request.Elevation &&
                l.Area == request.Area
            )), Times.Once
        );

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Once
        );
    }
    [Fact]
    public async Task UpdateAsync_LocationDoesNotExist_ReturnsNull()
    {
        int villageId = 1;
        int id = 1;

        var result = await _service.UpdateAsync(villageId, id, null!);

        Assert.Null(result);

        _repositoryMock.Verify(
            r => r.GetByIdAsync(villageId, id), Times.Once
        );

        _repositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_LocationExists_UpdatesSuccessfully()
    {
        int villageId = 1;
        int id = 1;

        var location = new VillageLocation
        {
            Id = id,
            VillageId = villageId,
            Latitude = 32.1,
            Longitude = 35.1,
            Description = "Old Location"
        };

        var request = new UpdateVillageLocationRequest
        {
            Latitude = 32.2,
            Longitude = 35.2,
            Description = "Updated Location",
            Elevation = 500,
            Area = 100
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(villageId, id)).ReturnsAsync(location);
        var result = await _service.UpdateAsync(villageId, id, request);

        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal(villageId, result.VillageId);
        Assert.Equal(request.Latitude, result.Latitude);
        Assert.Equal(request.Longitude, result.Longitude);
        Assert.Equal(request.Description, result.Description);
        Assert.Equal(request.Elevation, result.Elevation);
        Assert.Equal(request.Area, result.Area);

        _repositoryMock.Verify(
            r => r.GetByIdAsync(villageId, id), Times.Once
        );

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Once
        );
    }
    [Fact]
    public async Task DeleteAsync_LocationDoesNotExist_ReturnsFalse()
    {
        int villageId = 1;
        int id = 1;

        var result = await _service.DeleteAsync(villageId, id);

        Assert.False(result);

        _repositoryMock.Verify(
            r => r.GetByIdAsync(villageId, id), Times.Once
        );

        _repositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_LocationExists_DeletesSuccessfully()
    {
        int villageId = 1;
        int id = 1;

        var location = new VillageLocation
        {
            Id = id,
            VillageId = villageId
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(villageId, id)).ReturnsAsync(location);

        var result = await _service.DeleteAsync(villageId, id);

        Assert.True(result);

        _repositoryMock.Verify(
            r => r.GetByIdAsync(villageId, id), Times.Once
        );

        _repositoryMock.Verify(
            r => r.DeleteAsync(location), Times.Once
        );

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Once
        );
    }
}
