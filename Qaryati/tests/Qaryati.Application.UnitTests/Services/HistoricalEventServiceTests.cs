
using FluentValidation;
using FluentValidation.Results;
using Moq;
using Qaryati.Application.Exceptions;
using Qaryati.Application.History.Classes;
using Qaryati.Application.History.Mappers;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Contracts.DTO.Requests.History;
using Qaryati.Domain.History;
using Qaryati.Domain.Villages;

namespace Qaryati.Application.UnitTests.Services;

public class HistoricalEventServiceTests
{
    private readonly Mock<IHistoricalEventRepository> _repository = new();
    private readonly Mock<IVillageRepository> _villageRepository = new();

    private readonly Mock<IValidator<CreateHistoricalEventRequest>>
        _createValidator = new();

    private readonly Mock<IValidator<UpdateHistoricalEventRequest>>
        _updateValidator = new();

    private readonly HistoricalEventMapper _mapper = new();

    private HistoricalEventService CreateService()
    {
        _createValidator
            .Setup(x => x.ValidateAsync(
                It.IsAny<IValidationContext>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _updateValidator
            .Setup(x => x.ValidateAsync(
                It.IsAny<IValidationContext>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        return new HistoricalEventService(
            _repository.Object,
            _villageRepository.Object,
            _mapper,
            _createValidator.Object,
            _updateValidator.Object);
    }

    private static HistoricalEvent CreateEvent(
        int id = 1,
        int villageId = 1)
    {
        return new HistoricalEvent
        {
            Id = id,
            VillageId = villageId,
            Title = "Historical Event",
            Description = "Historical description",
            EventDate = new DateTime(1948, 5, 15),
            IsApproximateDate = false
        };
    }

    private void SetupExistingVillage(int villageId = 1)
    {
        _villageRepository
            .Setup(x => x.GetByIdAsync(villageId))
            .ReturnsAsync(new Village { Id = villageId });
    }

    [Fact]
    public async Task GetByVillageAsync_VillageNotFound_ThrowsException()
    {
        _villageRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Village?)null);

        var service = CreateService();

        await Assert.ThrowsAsync<VillageNotFoundException>(
            () => service.GetByVillageAsync(1));

        _repository.Verify(
            x => x.GetByVillageIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByVillageAsync_ExistingVillage_ReturnsEvents()
    {
        SetupExistingVillage();

        _repository
            .Setup(x => x.GetByVillageIdAsync(1))
            .ReturnsAsync(new List<HistoricalEvent>
            {
                CreateEvent(1),
                CreateEvent(2)
            });

        var result = await CreateService().GetByVillageAsync(1);

        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].Id);
        Assert.Equal(2, result[1].Id);
    }

    [Fact]
    public async Task GetByVillageAsync_NoEvents_ReturnsEmptyList()
    {
        SetupExistingVillage();

        _repository
            .Setup(x => x.GetByVillageIdAsync(1))
            .ReturnsAsync(new List<HistoricalEvent>());

        var result = await CreateService().GetByVillageAsync(1);

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_WrongVillage_ThrowsException()
    {
        _repository
            .Setup(x => x.GetByIdAsync(10))
            .ReturnsAsync(CreateEvent(10, 2));

        await Assert.ThrowsAsync<HistoricalEventNotFoundException>(
            () => CreateService().GetByIdAsync(1, 10));
    }

    [Fact]
    public async Task GetByIdAsync_EventNotFound_ThrowsException()
    {
        _repository
            .Setup(x => x.GetByIdAsync(10))
            .ReturnsAsync((HistoricalEvent?)null);

        await Assert.ThrowsAsync<HistoricalEventNotFoundException>(
            () => CreateService().GetByIdAsync(1, 10));
    }

    [Fact]
    public async Task GetByIdAsync_ExistingEvent_ReturnsResponse()
    {
        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(CreateEvent());

        var result = await CreateService().GetByIdAsync(1, 1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal(1, result.VillageId);
        Assert.Equal("Historical Event", result.Title);
        Assert.Equal("Historical description", result.Description);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_SavesEvent()
    {
        SetupExistingVillage();

        HistoricalEvent? savedEvent = null;

        _repository
            .Setup(x => x.AddAsync(It.IsAny<HistoricalEvent>()))
            .Callback<HistoricalEvent>(record =>
            {
                savedEvent = record;
                record.Id = 5;
            })
            .Returns(Task.CompletedTask);

        _repository
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        _repository
            .Setup(x => x.GetByIdAsync(5))
            .ReturnsAsync(() => savedEvent);

        var request = new CreateHistoricalEventRequest
        {
            Title = "New Event",
            Description = "Event description",
            EventDate = new DateTime(1950, 1, 1)
        };

        var result = await CreateService().CreateAsync(1, request);

        Assert.NotNull(result);
        Assert.Equal(5, result.Id);
        Assert.Equal("New Event", result.Title);
        Assert.Equal(1, result.VillageId);

        _repository.Verify(
            x => x.AddAsync(It.IsAny<HistoricalEvent>()),
            Times.Once);

        _repository.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_VillageNotFound_ThrowsException()
    {
        _villageRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Village?)null);

        var request = new CreateHistoricalEventRequest
        {
            Title = "New Event",
            Description = "Event description"
        };

        await Assert.ThrowsAsync<VillageNotFoundException>(
            () => CreateService().CreateAsync(1, request));

        _repository.Verify(
            x => x.AddAsync(It.IsAny<HistoricalEvent>()),
            Times.Never);

        _repository.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_InvalidRequest_ThrowsValidationException()
    {
        SetupExistingVillage();

        var service = CreateService();

        _createValidator
    .Setup(x => x.ValidateAsync(
        It.IsAny<IValidationContext>(),
        It.IsAny<CancellationToken>()))
    .ThrowsAsync(new ValidationException(
        new List<ValidationFailure>
        {
            new("Title", "Event title is required.")
        }));
        var request = new CreateHistoricalEventRequest
        {
            Title = "",
            Description = "Description"
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => service.CreateAsync(1, request));

        Assert.Contains(
            exception.Errors,
            error => error.PropertyName == "Title");

        _repository.Verify(
            x => x.AddAsync(It.IsAny<HistoricalEvent>()),
            Times.Never);

        _repository.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ExistingEvent_UpdatesAndSaves()
    {
        var record = CreateEvent();

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(record);

        _repository
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        var request = new UpdateHistoricalEventRequest
        {
            Title = "Updated Event",
            Description = "Updated description",
            IsApproximateDate = true
        };

        var result = await CreateService().UpdateAsync(1, 1, request);

        Assert.NotNull(result);
        Assert.Equal("Updated Event", result.Title);
        Assert.Equal("Updated description", result.Description);
        Assert.True(result.IsApproximateDate);

        _repository.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_EventNotFound_ThrowsException()
    {
        _repository
            .Setup(x => x.GetByIdAsync(10))
            .ReturnsAsync((HistoricalEvent?)null);

        var request = new UpdateHistoricalEventRequest
        {
            Title = "Updated Event",
            Description = "Updated description"
        };

        await Assert.ThrowsAsync<HistoricalEventNotFoundException>(
            () => CreateService().UpdateAsync(1, 10, request));

        _repository.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WrongVillage_ThrowsException()
    {
        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(CreateEvent(1, 2));

        var request = new UpdateHistoricalEventRequest
        {
            Title = "Updated Event",
            Description = "Updated description"
        };

        await Assert.ThrowsAsync<HistoricalEventNotFoundException>(
            () => CreateService().UpdateAsync(1, 1, request));

        _repository.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_InvalidRequest_ThrowsValidationException()
    {
        var record = CreateEvent();

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(record);

        var service = CreateService();

        _updateValidator
    .Setup(x => x.ValidateAsync(
        It.IsAny<IValidationContext>(),
        It.IsAny<CancellationToken>()))
    .ThrowsAsync(new ValidationException(
        new List<ValidationFailure>
        {
            new("Description", "Event description is required.")
        }));
        var request = new UpdateHistoricalEventRequest
        {
            Title = "Updated Event",
            Description = ""
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => service.UpdateAsync(1, 1, request));

        Assert.Contains(
            exception.Errors,
            error => error.PropertyName == "Description");

        Assert.Equal("Historical Event", record.Title);
        Assert.Equal("Historical description", record.Description);

        _repository.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ExistingEvent_RemovesAndSaves()
    {
        var record = CreateEvent();

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(record);

        _repository
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        var result = await CreateService().DeleteAsync(1, 1);

        Assert.True(result);

        _repository.Verify(
            x => x.Remove(record),
            Times.Once);

        _repository.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WrongVillage_ThrowsException()
    {
        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(CreateEvent(1, 2));

        await Assert.ThrowsAsync<HistoricalEventNotFoundException>(
            () => CreateService().DeleteAsync(1, 1));

        _repository.Verify(
            x => x.Remove(It.IsAny<HistoricalEvent>()),
            Times.Never);

        _repository.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_EventNotFound_ThrowsException()
    {
        _repository
            .Setup(x => x.GetByIdAsync(10))
            .ReturnsAsync((HistoricalEvent?)null);

        await Assert.ThrowsAsync<HistoricalEventNotFoundException>(
            () => CreateService().DeleteAsync(1, 10));

        _repository.Verify(
            x => x.Remove(It.IsAny<HistoricalEvent>()),
            Times.Never);

        _repository.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }
}
