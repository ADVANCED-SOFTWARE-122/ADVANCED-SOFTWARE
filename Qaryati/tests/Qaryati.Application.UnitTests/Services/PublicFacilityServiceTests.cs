
using Moq;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Facilities.Classes;
using Qaryati.Application.Facilities.Interfaces;
using Qaryati.Application.Facilities.Mappers;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Domain.Facilities;
using Qaryati.Domain.Villages;
using Qaryati.Application.Validation;
using Qaryati.Contracts.DTO.Requests.Facilities;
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

    [Fact]
    public async Task GetByIdAsync_FacilityExists_ReturnsFacility()
    {
        int villageId = 1, facilityId = 10;
        var facility = new PublicFacility(villageId, "Hospital", (Qaryati.Domain.Enums.FacilityType)1,
            "Public hospital", "City center", 32.2, 35.3);

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, facilityId)).ReturnsAsync(facility);

        var result = await _service.GetByIdAsync(villageId, facilityId);

        Assert.NotNull(result);
        Assert.Equal("Hospital", result.Name);
        Assert.Equal("Public hospital", result.Description);
        Assert.Equal("City center", result.LocationDescription);
        Assert.Equal(32.2, result.Latitude);
        Assert.Equal(35.3, result.Longitude);
        Assert.Equal(villageId, result.VillageId);

        _repositoryMock.Verify(x => x.GetByIdAsync(villageId, facilityId), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_FacilityNotFound_ThrowsException()
    {
        int villageId = 1, facilityId = 99;

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, facilityId)).ReturnsAsync((PublicFacility?)null);

        await Assert.ThrowsAsync<PublicFacilityNotFoundException>(() => _service.GetByIdAsync(villageId, facilityId));

        _repositoryMock.Verify(x => x.GetByIdAsync(villageId, facilityId), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesFacility()
    {
        int villageId = 1;
        var request = new CreatePublicFacilityRequest
        {
            Name = "Hospital",
            Description = "Public hospital",
            Type = (Qaryati.Contracts.Enums.Facilities.FacilityType)1,
            LocationDescription = "City center",
            Latitude = 32.2,
            Longitude = 35.3
        };

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });
        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, It.IsAny<int>()))
            .ReturnsAsync((int v, int id) => new PublicFacility(v, request.Name, (Qaryati.Domain.Enums.FacilityType)request.Type!.Value,
                request.Description, request.LocationDescription, request.Latitude, request.Longitude));

        var result = await _service.CreateAsync(villageId, request);

        Assert.Equal("Hospital", result.Name);
        Assert.Equal("City center", result.LocationDescription);
        Assert.Equal(32.2, result.Latitude);
        Assert.Equal(35.3, result.Longitude);
        Assert.Equal(villageId, result.VillageId);

        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<PublicFacility>()), Times.Once);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_InvalidName_ThrowsValidationException()
    {
        int villageId = 1;
        var request = new CreatePublicFacilityRequest
        {
            Name = "",
            Type = (Qaryati.Contracts.Enums.Facilities.FacilityType)1
        };

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });

        await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => _service.CreateAsync(villageId, request));

        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<PublicFacility>()), Times.Never);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_InvalidCoordinates_ThrowsValidationException()
    {
        int villageId = 1;
        var request = new CreatePublicFacilityRequest
        {
            Name = "Hospital",
            Type = (Qaryati.Contracts.Enums.Facilities.FacilityType)1,
            Latitude = 100,
            Longitude = 35.3
        };

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });

        await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => _service.CreateAsync(villageId, request));

        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<PublicFacility>()), Times.Never);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_VillageNotFound_ThrowsException()
    {
        int villageId = 99;
        var request = new CreatePublicFacilityRequest
        {
            Name = "Hospital",
            Type = (Qaryati.Contracts.Enums.Facilities.FacilityType)1
        };

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync((Village?)null);

        await Assert.ThrowsAsync<VillageNotFoundException>(() => _service.CreateAsync(villageId, request));

        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<PublicFacility>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesFacility()
    {
        int villageId = 1, facilityId = 10;
        var facility = new PublicFacility(villageId, "Hospital", (Qaryati.Domain.Enums.FacilityType)1);
        var request = new UpdatePublicFacilityRequest
        {
            Name = "School",
            Description = "Public school",
            Type = (Qaryati.Contracts.Enums.Facilities.FacilityType)1,
            LocationDescription = "City center",
            Latitude = 32.2,
            Longitude = 35.3
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, facilityId)).ReturnsAsync(facility);

        var result = await _service.UpdateAsync(villageId, facilityId, request);

        Assert.Equal("School", result.Name);
        Assert.Equal("Public school", result.Description);
        Assert.Equal("City center", result.LocationDescription);
        Assert.Equal(32.2, result.Latitude);
        Assert.Equal(35.3, result.Longitude);
        Assert.Equal("School", facility.Name);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_InvalidName_ThrowsValidationException()
    {
        int villageId = 1, facilityId = 10;
        var facility = new PublicFacility(villageId, "Hospital", (Qaryati.Domain.Enums.FacilityType)1);
        var request = new UpdatePublicFacilityRequest
        {
            Name = "",
            Type = (Qaryati.Contracts.Enums.Facilities.FacilityType)1
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, facilityId)).ReturnsAsync(facility);

        await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => _service.UpdateAsync(villageId, facilityId, request));

        Assert.Equal("Hospital", facility.Name);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_InvalidCoordinates_ThrowsValidationException()
    {
        int villageId = 1, facilityId = 10;
        var facility = new PublicFacility(villageId, "Hospital", (Qaryati.Domain.Enums.FacilityType)1);
        var request = new UpdatePublicFacilityRequest
        {
            Name = "School",
            Type = (Qaryati.Contracts.Enums.Facilities.FacilityType)1,
            Latitude = 100,
            Longitude = 35.3
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, facilityId)).ReturnsAsync(facility);

        await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => _service.UpdateAsync(villageId, facilityId, request));

        Assert.Equal("Hospital", facility.Name);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_FacilityNotFound_ThrowsException()
    {
        int villageId = 1, facilityId = 99;
        var request = new UpdatePublicFacilityRequest
        {
            Name = "School",
            Type = (Qaryati.Contracts.Enums.Facilities.FacilityType)1
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, facilityId)).ReturnsAsync((PublicFacility?)null);

        await Assert.ThrowsAsync<PublicFacilityNotFoundException>(() => _service.UpdateAsync(villageId, facilityId, request));

        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_FacilityExists_DeletesFacility()
    {
        int villageId = 1, facilityId = 10;
        var facility = new PublicFacility(villageId, "Hospital", (Qaryati.Domain.Enums.FacilityType)1);

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, facilityId)).ReturnsAsync(facility);

        await _service.DeleteAsync(villageId, facilityId);

        _repositoryMock.Verify(x => x.DeleteAsync(facility), Times.Once);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_FacilityNotFound_ThrowsException()
    {
        int villageId = 1, facilityId = 99;

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, facilityId)).ReturnsAsync((PublicFacility?)null);

        await Assert.ThrowsAsync<PublicFacilityNotFoundException>(() => _service.DeleteAsync(villageId, facilityId));

        _repositoryMock.Verify(x => x.DeleteAsync(It.IsAny<PublicFacility>()), Times.Never);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

}
