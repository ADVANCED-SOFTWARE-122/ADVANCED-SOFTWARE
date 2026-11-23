
using Moq;
using Qaryati.Application.Economy.Classes;
using Qaryati.Application.Economy.Interfaces;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Mappers;
using Qaryati.Application.Validation;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Domain.Economy;
using Qaryati.Domain.Villages;
using Qaryati.Contracts.DTO.Requests.Economy;
using Xunit;

namespace Qaryati.Application.UnitTests.Services;

public class EconomicActivityServiceTests
{
    private readonly Mock<IEconomicActivityRepository> _repositoryMock = new();
    private readonly Mock<IVillageRepository> _villageRepositoryMock = new();
    private readonly EconomicActivityService _service;

    public EconomicActivityServiceTests()
    {
        _service = new EconomicActivityService(
            _repositoryMock.Object,
            _villageRepositoryMock.Object,
            new EconomicActivityMapper(),
            new CreateEconomicActivityValidator(),
            new UpdateEconomicActivityValidator()
        );
    }

    [Fact]
    public async Task GetByVillageAsync_VillageExists_ReturnsActivities()
    {     
        int villageId = 1;

        var village = new Village { Id = villageId };
        var activities = new List<EconomicActivity>
        {
            new EconomicActivity(
                villageId,
                "Agriculture",
                (Qaryati.Domain.Enums.EconomicActivityType)1,
                "Farming")
        };

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(village);
        _repositoryMock.Setup(x => x.GetByVillageAsync(villageId)).ReturnsAsync(activities);     
        var result = await _service.GetByVillageAsync(villageId);

        
        Assert.Single(result);
        Assert.Equal("Agriculture", result[0].Name);
        Assert.Equal(villageId, result[0].VillageId);

        _repositoryMock.Verify( x => x.GetByVillageAsync(villageId),Times.Once);
    }

    [Fact]
    public async Task GetByVillageAsync_NoActivities_ReturnsEmptyList()
    {
        
        int villageId = 1;

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });
        _repositoryMock.Setup(x => x.GetByVillageAsync(villageId)).ReturnsAsync(new List<EconomicActivity>());
        var result = await _service.GetByVillageAsync(villageId); 
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByVillageAsync_VillageNotFound_ThrowsException()
    {
       
        int villageId = 99;
        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync((Village?)null);      
        await Assert.ThrowsAsync<VillageNotFoundException>(() => _service.GetByVillageAsync(villageId));
        _repositoryMock.Verify(x => x.GetByVillageAsync(It.IsAny<int>()),Times.Never);
    }


    [Fact]
    public async Task GetByIdAsync_ActivityExists_ReturnsActivity()
    {
        int villageId = 1;
        int activityId = 10;

        var activity = new EconomicActivity(
            villageId, "Agriculture",
            (Qaryati.Domain.Enums.EconomicActivityType)1, "Farming");

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, activityId)).ReturnsAsync(activity);

        var result = await _service.GetByIdAsync(villageId, activityId);

        Assert.NotNull(result);
        Assert.Equal("Agriculture", result.Name);
        Assert.Equal("Farming", result.Description);
        Assert.Equal(villageId, result.VillageId);

        _repositoryMock.Verify(x => x.GetByIdAsync(villageId, activityId), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ActivityNotFound_ThrowsException()
    {
        int villageId = 1;
        int activityId = 99;

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, activityId)).ReturnsAsync((EconomicActivity?)null);

        await Assert.ThrowsAsync<EconomicActivityNotFoundException>(() => _service.GetByIdAsync(villageId, activityId));

        _repositoryMock.Verify(x => x.GetByIdAsync(villageId, activityId), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesActivity()
    {
        int villageId = 1;
        var request = new CreateEconomicActivityRequest
        {
            Name = "Agriculture",
            Description = "Farming",
            Type = (Qaryati.Contracts.Enums.Economy.EconomicActivityType)1
        };

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });
        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, It.IsAny<int>()))
            .ReturnsAsync((int v, int id) => new EconomicActivity(v, request.Name, (Qaryati.Domain.Enums.EconomicActivityType)request.Type!.Value, request.Description));

        var result = await _service.CreateAsync(villageId, request);

        Assert.Equal("Agriculture", result.Name);
        Assert.Equal(villageId, result.VillageId);
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<EconomicActivity>()), Times.Once);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_InvalidRequest_ThrowsValidationException()
    {
        int villageId = 1;
        var request = new CreateEconomicActivityRequest
        {
            Name = "",
            Type = (Qaryati.Contracts.Enums.Economy.EconomicActivityType)1
        };

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });

        await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => _service.CreateAsync(villageId, request));

        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<EconomicActivity>()), Times.Never);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_VillageNotFound_ThrowsException()
    {
        int villageId = 99;
        var request = new CreateEconomicActivityRequest
        {
            Name = "Agriculture",
            Type = (Qaryati.Contracts.Enums.Economy.EconomicActivityType)1
        };

        _villageRepositoryMock.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync((Village?)null);

        await Assert.ThrowsAsync<VillageNotFoundException>(() => _service.CreateAsync(villageId, request));

        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<EconomicActivity>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesActivity()
    {
        int villageId = 1, activityId = 10;
        var activity = new EconomicActivity(villageId, "Agriculture", (Qaryati.Domain.Enums.EconomicActivityType)1, "Farming");
        var request = new UpdateEconomicActivityRequest
        {
            Name = "Industry",
            Description = "Manufacturing",
            Type = (Qaryati.Contracts.Enums.Economy.EconomicActivityType)1
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, activityId)).ReturnsAsync(activity);

        var result = await _service.UpdateAsync(villageId, activityId, request);

        Assert.Equal("Industry", result.Name);
        Assert.Equal("Manufacturing", result.Description);
        Assert.Equal("Industry", activity.Name);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_InvalidRequest_ThrowsValidationException()
    {
        int villageId = 1, activityId = 10;
        var activity = new EconomicActivity(villageId, "Agriculture", (Qaryati.Domain.Enums.EconomicActivityType)1);
        var request = new UpdateEconomicActivityRequest
        {
            Name = "",
            Type = (Qaryati.Contracts.Enums.Economy.EconomicActivityType)1
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, activityId)).ReturnsAsync(activity);

        await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => _service.UpdateAsync(villageId, activityId, request));

        Assert.Equal("Agriculture", activity.Name);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ActivityNotFound_ThrowsException()
    {
        int villageId = 1, activityId = 99;
        var request = new UpdateEconomicActivityRequest
        {
            Name = "Industry",
            Type = (Qaryati.Contracts.Enums.Economy.EconomicActivityType)1
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, activityId)).ReturnsAsync((EconomicActivity?)null);

        await Assert.ThrowsAsync<EconomicActivityNotFoundException>(() => _service.UpdateAsync(villageId, activityId, request));

        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ActivityExists_DeletesActivity()
    {
        int villageId = 1, activityId = 10;
        var activity = new EconomicActivity(villageId, "Agriculture", (Qaryati.Domain.Enums.EconomicActivityType)1);

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, activityId)).ReturnsAsync(activity);

        await _service.DeleteAsync(villageId, activityId);

        _repositoryMock.Verify(x => x.DeleteAsync(activity), Times.Once);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ActivityNotFound_ThrowsException()
    {
        int villageId = 1, activityId = 99;

        _repositoryMock.Setup(x => x.GetByIdAsync(villageId, activityId)).ReturnsAsync((EconomicActivity?)null);

        await Assert.ThrowsAsync<EconomicActivityNotFoundException>(() => _service.DeleteAsync(villageId, activityId));

        _repositoryMock.Verify(x => x.DeleteAsync(It.IsAny<EconomicActivity>()), Times.Never);
        _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

}
