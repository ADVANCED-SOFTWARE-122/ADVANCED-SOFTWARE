
using Moq;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Facilities.Classes;
using Qaryati.Application.Facilities.Interfaces;
using Qaryati.Application.Facilities.Mappers;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Domain.Facilities;
using Qaryati.Domain.Villages;
using Qaryati.Application.Validation;
using Xunit;

namespace Qaryati.Application.UnitTests.Services;

public class PublicFacilityServiceTests
{
    private readonly Mock<IPublicFacilityRepository> _repositoryMock = new();
    private readonly Mock<IVillageRepository> _villageRepositoryMock = new();
    private readonly PublicFacilityService _service;

    public PublicFacilityServiceTests()
    {
        _service = new PublicFacilityService(
            _repositoryMock.Object,
            _villageRepositoryMock.Object,
            new PublicFacilityMapper(),
            new CreatePublicFacilityValidator(),
            new UpdatePublicFacilityValidator()
        );
    }

    [Fact]
    public async Task GetByVillageAsync_VillageExists_ReturnsFacilities()
    {
        int villageId = 1;
        var village = new Village { Id = villageId };
        var facilities = new List<PublicFacility>
        {
            new PublicFacility(villageId, "Hospital", (Qaryati.Domain.Enums.FacilityType)1, "Public hospital")
        };

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(village);
        _repositoryMock.Setup(x => x.GetByVillageAsync(villageId)).ReturnsAsync(facilities);

        var result = await _service.GetByVillageAsync(villageId);

        Assert.Single(result);
        Assert.Equal("Hospital", result[0].Name);
        Assert.Equal("Public hospital", result[0].Description);
        Assert.Equal(villageId, result[0].VillageId);
        _repositoryMock.Verify(x => x.GetByVillageAsync(villageId), Times.Once);
    }

    [Fact]
    public async Task GetByVillageAsync_NoFacilities_ReturnsEmptyList()
    {
        int villageId = 1;

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });
        _repositoryMock.Setup(x => x.GetByVillageAsync(villageId)).ReturnsAsync(new List<PublicFacility>());

        var result = await _service.GetByVillageAsync(villageId);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByVillageAsync_VillageNotFound_ThrowsException()
    {
        int villageId = 99;
        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync((Village?)null);
        await Assert.ThrowsAsync<VillageNotFoundException>(() => _service.GetByVillageAsync(villageId));

        _repositoryMock.Verify(x => x.GetByVillageAsync(It.IsAny<int>()), Times.Never);
    }
}
