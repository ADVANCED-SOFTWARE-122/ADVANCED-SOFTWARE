
using Moq;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Heritage.Classes;
using Qaryati.Application.Heritage.Interfaces;
using Qaryati.Application.Heritage.Mappers;
using Qaryati.Application.Validation;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Domain.Heritage;
using Qaryati.Domain.Villages;
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.Heritage;
using Xunit;

namespace Qaryati.Application.UnitTests.Services;

public class HeritageSiteServiceTests
{
    private readonly Mock<IHeritageSiteRepository> _repositoryMock = new();
    private readonly Mock<IVillageRepository> _villageRepositoryMock = new();
    private readonly HeritageSiteService _service;

    public HeritageSiteServiceTests()
    {
        _service = new HeritageSiteService(
            _repositoryMock.Object,
            _villageRepositoryMock.Object,
            new HeritageSiteMapper(),
            new CreateHeritageSiteValidator(),
            new UpdateHeritageSiteValidator()
        );
    }

    [Fact]
    public async Task GetByVillageAsync_VillageExists_ReturnsSites()
    {
        int villageId = 1;
        var village = new Village { Id = villageId };
        var sites = new List<HeritageSite>
        {
            new HeritageSite
            {
                Id = 10,
                VillageId = villageId,
                Name = "Old Mosque",
                Description = "Historical mosque",
                Type = (Qaryati.Domain.Enums.HeritageSiteType)1
            }
        };

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(village);
        _repositoryMock.Setup(x => x.GetByVillageAsync(villageId)).ReturnsAsync(sites);

        var result = await _service.GetByVillageAsync(villageId);

        Assert.Single(result);
        Assert.Equal(10, result[0].Id);
        Assert.Equal("Old Mosque", result[0].Name);
        Assert.Equal("Historical mosque", result[0].Description);
        Assert.Equal(villageId, result[0].VillageId);
        _repositoryMock.Verify(x => x.GetByVillageAsync(villageId), Times.Once);
    }

    [Fact]
    public async Task GetByVillageAsync_NoSites_ReturnsEmptyList()
    {
        int villageId = 1;

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });
        _repositoryMock.Setup(x => x.GetByVillageAsync(villageId)).ReturnsAsync(new List<HeritageSite>());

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
    public async Task GetByIdAsync_SiteExists_ReturnsSite()
    {
        int villageId = 1;
        int siteId = 10;
        var site = new HeritageSite
        {
            Id = siteId,
            VillageId = villageId,
            Name = "Old Mosque",
            Description = "Historical mosque",
            Type = (Qaryati.Domain.Enums.HeritageSiteType)1,
            Latitude = 32.2,
            Longitude = 35.3
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, siteId)).ReturnsAsync(site);

        var result = await _service.GetByIdAsync(villageId, siteId);

        Assert.Equal(siteId, result.Id);
        Assert.Equal(villageId, result.VillageId);
        Assert.Equal("Old Mosque", result.Name);
        Assert.Equal("Historical mosque", result.Description);
        Assert.Equal(site.Latitude, result.Latitude);
        Assert.Equal(site.Longitude, result.Longitude);
        _repositoryMock.Verify(x => x.GetByIdAsync(villageId, siteId), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_SiteNotFound_ThrowsException()
    {
        int villageId = 1;
        int siteId = 99;

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, siteId)).ReturnsAsync((HeritageSite?)null);

        await Assert.ThrowsAsync<HeritageSiteNotFoundException>(() => _service.GetByIdAsync(villageId, siteId));

        _repositoryMock.Verify(x => x.GetByIdAsync(villageId, siteId), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesSite()
    {
        int villageId = 1;
        var request = new CreateHeritageSiteRequest
        {
            Name = "Old Mosque",
            Description = "Historical mosque",
            Type = HeritageSiteType.Religious,
            Latitude = 32.2,
            Longitude = 35.3
        };

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });
        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<HeritageSite>()))
            .Callback<HeritageSite>(site => site.Id = 10)
            .Returns(Task.CompletedTask);
        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, 10))
            .ReturnsAsync(() => new HeritageSite
            {
                Id = 10,
                VillageId = villageId,
                Name = request.Name,
                Description = request.Description,
                Type = (Qaryati.Domain.Enums.HeritageSiteType)request.Type,
                Latitude = request.Latitude,
                Longitude = request.Longitude
            });

        var result = await _service.CreateAsync(villageId, request);

        Assert.Equal(10, result.Id);
        Assert.Equal("Old Mosque", result.Name);
        Assert.Equal(villageId, result.VillageId);
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<HeritageSite>()), Times.Once);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_VillageNotFound_ThrowsException()
    {
        int villageId = 99;
        var request = new CreateHeritageSiteRequest { Name = "Old Mosque" };

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync((Village?)null);

        await Assert.ThrowsAsync<VillageNotFoundException>(() => _service.CreateAsync(villageId, request));

        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<HeritageSite>()), Times.Never);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_InvalidName_ThrowsValidationException()
    {
        int villageId = 1;
        var request = new CreateHeritageSiteRequest { Name = "   " };

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });

        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(villageId, request));

        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<HeritageSite>()), Times.Never);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_InvalidCoordinates_ThrowsValidationException()
    {
        int villageId = 1;
        var request = new CreateHeritageSiteRequest
        {
            Name = "Old Mosque",
            Latitude = 100,
            Longitude = 35.3
        };

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });

        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(villageId, request));

        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<HeritageSite>()), Times.Never);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesSite()
    {
        int villageId = 1;
        int siteId = 10;
        var site = new HeritageSite
        {
            Id = siteId,
            VillageId = villageId,
            Name = "Old Mosque"
        };
        var request = new UpdateHeritageSiteRequest
        {
            Name = "New Mosque",
            Description = "Updated description",
            Type = HeritageSiteType.Religious,
            Latitude = 32.2,
            Longitude = 35.3
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, siteId)).ReturnsAsync(site);

        var result = await _service.UpdateAsync(villageId, siteId, request);

        Assert.Equal("New Mosque", result.Name);
        Assert.Equal("Updated description", result.Description);
        Assert.Equal(siteId, result.Id);
        Assert.Equal(villageId, result.VillageId);
        Assert.Equal(32.2, result.Latitude);
        Assert.Equal(35.3, result.Longitude);
        Assert.Equal("New Mosque", site.Name);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_SiteNotFound_ThrowsException()
    {
        int villageId = 1;
        int siteId = 99;
        var request = new UpdateHeritageSiteRequest { Name = "New Mosque" };

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, siteId)).ReturnsAsync((HeritageSite?)null);

        await Assert.ThrowsAsync<HeritageSiteNotFoundException>(() => _service.UpdateAsync(villageId, siteId, request));

        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_InvalidName_ThrowsValidationException()
    {
        int villageId = 1;
        int siteId = 10;
        var site = new HeritageSite { Id = siteId, VillageId = villageId, Name = "Old Mosque" };
        var request = new UpdateHeritageSiteRequest { Name = "   " };

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, siteId)).ReturnsAsync(site);

        await Assert.ThrowsAsync<ValidationException>(() => _service.UpdateAsync(villageId, siteId, request));

        Assert.Equal("Old Mosque", site.Name);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_InvalidCoordinates_ThrowsValidationException()
    {
        int villageId = 1;
        int siteId = 10;
        var site = new HeritageSite { Id = siteId, VillageId = villageId, Name = "Old Mosque" };
        var request = new UpdateHeritageSiteRequest
        {
            Name = "New Mosque",
            Type = HeritageSiteType.Religious,
            Latitude = 100,
            Longitude = 35.3
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, siteId)).ReturnsAsync(site);

        await Assert.ThrowsAsync<ValidationException>(() => _service.UpdateAsync(villageId, siteId, request));

        Assert.Equal("Old Mosque", site.Name);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_SiteExists_DeletesSite()
    {
        int villageId = 1;
        int siteId = 10;
        var site = new HeritageSite
        {
            Id = siteId,
            VillageId = villageId,
            Name = "Old Mosque"
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, siteId)).ReturnsAsync(site);

        await _service.DeleteAsync(villageId, siteId);

        _repositoryMock.Verify(x => x.DeleteAsync(site), Times.Once);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_SiteNotFound_ThrowsException()
    {
        int villageId = 1;
        int siteId = 99;

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, siteId)).ReturnsAsync((HeritageSite?)null);

        await Assert.ThrowsAsync<HeritageSiteNotFoundException>(() => _service.DeleteAsync(villageId, siteId));

        _repositoryMock.Verify(x => x.DeleteAsync(It.IsAny<HeritageSite>()), Times.Never);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

}
