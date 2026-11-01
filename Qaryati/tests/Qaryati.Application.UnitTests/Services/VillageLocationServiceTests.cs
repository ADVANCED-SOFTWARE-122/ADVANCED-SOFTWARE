using Moq;
using Xunit;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Application.Services.Classes;

namespace Qaryati.Application.Tests.Services;
using Qaryati.Contracts.DTO.Requests.Geography;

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
            r => r.VillageExistsAsync(villageId),Times.Once
        );

        _repositoryMock.Verify(
            r => r.GetAllAsync(It.IsAny<int>()),Times.Never);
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
    public async Task CreateAsync_VillageDoesNotExist_ReturnsNull()
    {
        int villageId = 1;
        _repositoryMock.Setup(r => r.VillageExistsAsync(villageId)).ReturnsAsync(false);

        var result = await _service.CreateAsync(villageId, null!);

        Assert.Null(result);

        _repositoryMock.Verify(
            r => r.VillageExistsAsync(villageId), Times.Once
        );

        _repositoryMock.VerifyNoOtherCalls();
    }
    [Fact]
    public async Task CreateAsync_VillageExists_CreatesLocationSuccessfully()
    {

        int villageId = 1;
        var request = new CreateVillageLocationRequest{

        };

        _repositoryMock.Setup(r => r.VillageExistsAsync(villageId)).ReturnsAsync(true);

        var result = await _service.CreateAsync(villageId, request);

        Assert.NotNull(result);

        _repositoryMock.Verify(
            r => r.VillageExistsAsync(villageId), Times.Once
        );
        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Once
        );
    }
}
