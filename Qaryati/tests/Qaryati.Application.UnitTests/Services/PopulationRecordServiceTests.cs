
using Moq;
using Xunit;
using Qaryati.Application.Population.Classes;
using Qaryati.Application.Population.Interfaces;
using Qaryati.Application.Population.Mappers;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Domain.Population;
using Qaryati.Domain.Villages;
using Qaryati.Domain.Sources;
using Qaryati.Contracts.DTO.Requests.Population;


namespace Qaryati.Application.UnitTests.Services;

public class PopulationRecordServiceTests
{
    private readonly Mock<IPopulationRecordRepository> _repository = new();
    private readonly Mock<IVillageRepository> _villageRepository = new();
    private readonly PopulationRecordMapper _mapper = new();

    private PopulationRecordService Create()
    {
        return new PopulationRecordService(
            _repository.Object,
            _villageRepository.Object,
            _mapper
        );
    }

    [Fact]
    public async Task GetByVillageAsync_VillageDoesNotExist_ReturnsEmptyList()
    {
        int villageId = 1;
        _villageRepository.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync((Village?)null);

        var result = await Create().GetByVillageAsync(villageId);

        Assert.NotNull(result);
        Assert.Empty(result);

        _villageRepository.Verify(x => x.GetByIdAsync(villageId), Times.Once);
        _repository.VerifyNoOtherCalls();
        _villageRepository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetByVillageAsync_NoRecords_ReturnsEmptyList()
    {
        int villageId = 1;

        var village = new Village { Id = villageId };

        _villageRepository.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(village);
        _repository.Setup(x => x.GetByVillageAsync(villageId)).ReturnsAsync(new List<PopulationRecord>());

        var result = await Create().GetByVillageAsync(villageId);

        Assert.NotNull(result);
        Assert.Empty(result);

        _villageRepository.Verify(x => x.GetByIdAsync(villageId), Times.Once);
        _repository.Verify(x => x.GetByVillageAsync(villageId), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetByVillageAsync_OneRecord_ReturnsRecord()
    {
        int villageId = 1;

        var village = new Village { Id = villageId };

        var record = new PopulationRecord
        {
            Id = 1,
            VillageId = villageId,
            Population = 5000,
            ReferenceYear = 2025,
            SourceId = 2,
            Source = new InformationSource
            {
                Id = 2,
                Title = "Population Statistics"
            },
            Notes = "Official census"
        };

        _villageRepository.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(village);
        _repository.Setup(x => x.GetByVillageAsync(villageId)).ReturnsAsync(new List<PopulationRecord> { record });

        var result = await Create().GetByVillageAsync(villageId);

        Assert.Single(result);
        Assert.Equal(record.Id, result[0].Id);
        Assert.Equal(record.VillageId, result[0].VillageId);
        Assert.Equal(record.Population, result[0].Population);
        Assert.Equal(record.ReferenceYear, result[0].ReferenceYear);
        Assert.Equal(record.SourceId, result[0].SourceId);
        Assert.Equal(record.Source.Title, result[0].SourceTitle);
        Assert.Equal(record.Notes, result[0].Notes);

        _villageRepository.Verify(x => x.GetByIdAsync(villageId), Times.Once);
        _repository.Verify(x => x.GetByVillageAsync(villageId), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetByVillageAsync_MultipleRecords_ReturnsAllRecords()
    {
        int villageId = 1;
        var village = new Village { Id = villageId };
        var records = new List<PopulationRecord>
    {
        new PopulationRecord
        {
            Id = 1,
            VillageId = villageId,
            Population = 3000,
            ReferenceYear = 2020
        },
        new PopulationRecord
        {
            Id = 2,
            VillageId = villageId,
            Population = 4000,
            ReferenceYear = 2022
        },
        new PopulationRecord
        {
            Id = 3,
            VillageId = villageId,
            Population = 5000,
            ReferenceYear = 2025
        }
    };

        _villageRepository.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(village);
        _repository.Setup(x => x.GetByVillageAsync(villageId)).ReturnsAsync(records);

        var result = await Create().GetByVillageAsync(villageId);
        Assert.Equal(3, result.Count);

        Assert.Equal(1, result[0].Id);
        Assert.Equal(3000, result[0].Population);
        Assert.Equal(2020, result[0].ReferenceYear);

        Assert.Equal(2, result[1].Id);
        Assert.Equal(4000, result[1].Population);
        Assert.Equal(2022, result[1].ReferenceYear);

        Assert.Equal(3, result[2].Id);
        Assert.Equal(5000, result[2].Population);
        Assert.Equal(2025, result[2].ReferenceYear);

        _villageRepository.Verify(x => x.GetByIdAsync(villageId), Times.Once);
        _repository.Verify(x => x.GetByVillageAsync(villageId), Times.Once);
        _repository.VerifyNoOtherCalls();
    }


    [Fact]
    public async Task GetByIdAsync_RecordDoesNotExist_ReturnsNull()
    {
        int villageId = 1;
        int id = 2;

        _repository.Setup(x => x.GetByIdAsync(villageId, id)).ReturnsAsync((PopulationRecord?)null);

        var result = await Create().GetByIdAsync(villageId, id);

        Assert.Null(result);

        _repository.Verify(x => x.GetByIdAsync(villageId, id), Times.Once);
        _repository.VerifyNoOtherCalls();
        _villageRepository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetByIdAsync_RecordExists_ReturnsRecord()
    {
        int villageId = 1;
        int id = 2;

        var record = new PopulationRecord
        {
            Id = id,
            VillageId = villageId,
            Population = 5000,
            ReferenceYear = 2025,
            SourceId = 3,
            Source = new InformationSource
            {
                Id = 3,
                Title = "Population Statistics"
            },
            Notes = "Official census"
        };

        _repository.Setup(x => x.GetByIdAsync(villageId, id)).ReturnsAsync(record);

        var result = await Create().GetByIdAsync(villageId, id);

        Assert.NotNull(result);
        Assert.Equal(record.Id, result.Id);
        Assert.Equal(record.VillageId, result.VillageId);
        Assert.Equal(record.Population, result.Population);
        Assert.Equal(record.ReferenceYear, result.ReferenceYear);
        Assert.Equal(record.SourceId, result.SourceId);
        Assert.Equal(record.Source.Title, result.SourceTitle);
        Assert.Equal(record.Notes, result.Notes);

        _repository.Verify(x => x.GetByIdAsync(villageId, id), Times.Once);
        _repository.VerifyNoOtherCalls();
        _villageRepository.VerifyNoOtherCalls();
    }


    [Fact]
    public async Task CreateAsync_VillageDoesNotExist_ReturnsNull()
    {
        int villageId = 1;

        var request = new CreatePopulationRecordRequest
        {
            Population = 5000,
            ReferenceYear = 2025
        };

        _villageRepository.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync((Village?)null);

        var result = await Create().CreateAsync(villageId, request);

        Assert.Null(result);

        _villageRepository.Verify(x => x.GetByIdAsync(villageId), Times.Once);
        _villageRepository.VerifyNoOtherCalls();
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_RecordAlreadyExists_ThrowsException()
    {
        int villageId = 1;

        var request = new CreatePopulationRecordRequest
        {
            Population = 5000,
            ReferenceYear = 2025
        };

        _villageRepository.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });
        _repository.Setup(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, null)).ReturnsAsync(true);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Create().CreateAsync(villageId, request)
        );

        Assert.Equal("A population record already exists for this village and year.", exception.Message);

        _villageRepository.Verify(x => x.GetByIdAsync(villageId), Times.Once);
        _repository.Verify(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, null), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_SourceDoesNotExist_ThrowsException()
    {
        int villageId = 1;

        var request = new CreatePopulationRecordRequest
        {
            Population = 5000,
            ReferenceYear = 2025,
            SourceId = 3
        };

        _villageRepository.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });
        _repository.Setup(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, null)).ReturnsAsync(false);
        _repository.Setup(x => x.SourceExistsAsync(request.SourceId.Value)).ReturnsAsync(false);

        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => Create().CreateAsync(villageId, request)
        );

        Assert.Equal("The specified source does not exist.", exception.Message);

        _villageRepository.Verify(x => x.GetByIdAsync(villageId), Times.Once);
        _repository.Verify(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, null), Times.Once);
        _repository.Verify(x => x.SourceExistsAsync(request.SourceId.Value), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesSuccessfully()
    {
        int villageId = 1;

        var request = new CreatePopulationRecordRequest
        {
            Population = 5000,
            ReferenceYear = 2025,
            SourceId = 3,
            Notes = "Official census"
        };

        _villageRepository.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });
        _repository.Setup(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, null)).ReturnsAsync(false);
        _repository.Setup(x => x.SourceExistsAsync(3)).ReturnsAsync(true);

        PopulationRecord? savedRecord = null;

        _repository.Setup(x => x.AddAsync(It.IsAny<PopulationRecord>()))
            .Callback<PopulationRecord>(record =>
            {
                record.Id = 10;
                savedRecord = record;
            })
            .Returns(Task.CompletedTask);

        _repository.Setup(x => x.GetByIdAsync(villageId, 10))
            .ReturnsAsync(() => savedRecord);

        var result = await Create().CreateAsync(villageId, request);

        Assert.NotNull(result);
        Assert.Equal(10, result.Id);
        Assert.Equal(villageId, result.VillageId);
        Assert.Equal(request.Population, result.Population);
        Assert.Equal(request.ReferenceYear, result.ReferenceYear);
        Assert.Equal(request.SourceId, result.SourceId);
        Assert.Equal(request.Notes, result.Notes);

        _villageRepository.Verify(x => x.GetByIdAsync(villageId), Times.Once);
        _repository.Verify(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, null), Times.Once);
        _repository.Verify(x => x.SourceExistsAsync(3), Times.Once);
        _repository.Verify(x => x.AddAsync(It.IsAny<PopulationRecord>()), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.Verify(x => x.GetByIdAsync(villageId, 10), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_NoSource_CreatesSuccessfully()
    {
        int villageId = 1;

        var request = new CreatePopulationRecordRequest
        {
            Population = 3000,
            ReferenceYear = 2020,
            SourceId = null,
            Notes = "Estimated population"
        };

        _villageRepository.Setup(x => x.GetByIdAsync(villageId)).ReturnsAsync(new Village { Id = villageId });
        _repository.Setup(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, null)).ReturnsAsync(false);

        PopulationRecord? savedRecord = null;

        _repository.Setup(x => x.AddAsync(It.IsAny<PopulationRecord>()))
            .Callback<PopulationRecord>(record =>
            {
                record.Id = 11;
                savedRecord = record;
            })
            .Returns(Task.CompletedTask);

        _repository.Setup(x => x.GetByIdAsync(villageId, 11))
            .ReturnsAsync(() => savedRecord);

        var result = await Create().CreateAsync(villageId, request);

        Assert.NotNull(result);
        Assert.Equal(11, result.Id);
        Assert.Equal(request.Population, result.Population);
        Assert.Equal(request.ReferenceYear, result.ReferenceYear);
        Assert.Null(result.SourceId);
        Assert.Equal(request.Notes, result.Notes);

        _villageRepository.Verify(x => x.GetByIdAsync(villageId), Times.Once);
        _repository.Verify(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, null), Times.Once);
        _repository.Verify(x => x.AddAsync(It.IsAny<PopulationRecord>()), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.Verify(x => x.GetByIdAsync(villageId, 11), Times.Once);
        _repository.VerifyNoOtherCalls();
    }


    [Fact]
    public async Task UpdateAsync_RecordDoesNotExist_ReturnsNull()
    {
        int villageId = 1;
        int id = 2;

        var request = new UpdatePopulationRecordRequest
        {
            Population = 6000,
            ReferenceYear = 2025
        };

        _repository.Setup(x => x.GetByIdAsync(villageId, id)).ReturnsAsync((PopulationRecord?)null);

        var result = await Create().UpdateAsync(villageId, id, request);

        Assert.Null(result);

        _repository.Verify(x => x.GetByIdAsync(villageId, id), Times.Once);
        _repository.VerifyNoOtherCalls();
        _villageRepository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_RecordAlreadyExists_ThrowsException()
    {
        int villageId = 1;
        int id = 2;

        var record = new PopulationRecord
        {
            Id = id,
            VillageId = villageId,
            Population = 4000,
            ReferenceYear = 2020
        };

        var request = new UpdatePopulationRecordRequest
        {
            Population = 6000,
            ReferenceYear = 2025
        };

        _repository.Setup(x => x.GetByIdAsync(villageId, id)).ReturnsAsync(record);
        _repository.Setup(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, id)).ReturnsAsync(true);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().UpdateAsync(villageId, id, request));

        Assert.Equal("A population record already exists for this village and year.", exception.Message);
        Assert.Equal(4000, record.Population);
        Assert.Equal(2020, record.ReferenceYear);

        _repository.Verify(x => x.GetByIdAsync(villageId, id), Times.Once);
        _repository.Verify(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, id), Times.Once);
        _repository.VerifyNoOtherCalls();
        _villageRepository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_SourceDoesNotExist_ThrowsException()
    {
        int villageId = 1;
        int id = 2;

        var record = new PopulationRecord
        {
            Id = id,
            VillageId = villageId,
            Population = 4000,
            ReferenceYear = 2020
        };

        var request = new UpdatePopulationRecordRequest
        {
            Population = 6000,
            ReferenceYear = 2025,
            SourceId = 3
        };

        _repository.Setup(x => x.GetByIdAsync(villageId, id)).ReturnsAsync(record);
        _repository.Setup(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, id)).ReturnsAsync(false);
        _repository.Setup(x => x.SourceExistsAsync(3)).ReturnsAsync(false);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => Create().UpdateAsync(villageId, id, request));

        Assert.Equal("The specified source does not exist.", exception.Message);
        Assert.Equal(4000, record.Population);
        Assert.Equal(2020, record.ReferenceYear);

        _repository.Verify(x => x.GetByIdAsync(villageId, id), Times.Once);
        _repository.Verify(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, id), Times.Once);
        _repository.Verify(x => x.SourceExistsAsync(3), Times.Once);
        _repository.VerifyNoOtherCalls();
        _villageRepository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesSuccessfully()
    {
        int villageId = 1;
        int id = 2;

        var record = new PopulationRecord
        {
            Id = id,
            VillageId = villageId,
            Population = 4000,
            ReferenceYear = 2020,
            SourceId = 1,
            Notes = "Old population"
        };

        var request = new UpdatePopulationRecordRequest
        {
            Population = 6000,
            ReferenceYear = 2025,
            SourceId = 3,
            Notes = "Updated census"
        };

        _repository.Setup(x => x.GetByIdAsync(villageId, id)).ReturnsAsync(record);
        _repository.Setup(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, id)).ReturnsAsync(false);
        _repository.Setup(x => x.SourceExistsAsync(3)).ReturnsAsync(true);

        var result = await Create().UpdateAsync(villageId, id, request);

        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal(villageId, result.VillageId);
        Assert.Equal(request.Population, result.Population);
        Assert.Equal(request.ReferenceYear, result.ReferenceYear);
        Assert.Equal(request.SourceId, result.SourceId);
        Assert.Equal(request.Notes, result.Notes);

        Assert.Equal(request.Population, record.Population);
        Assert.Equal(request.ReferenceYear, record.ReferenceYear);
        Assert.Equal(request.SourceId, record.SourceId);
        Assert.Equal(request.Notes, record.Notes);

        _repository.Verify(x => x.GetByIdAsync(villageId, id), Times.Exactly(2));
        _repository.Verify(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, id), Times.Once);
        _repository.Verify(x => x.SourceExistsAsync(3), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
        _villageRepository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_NoSource_UpdatesSuccessfully()
    {
        int villageId = 1;
        int id = 2;

        var record = new PopulationRecord
        {
            Id = id,
            VillageId = villageId,
            Population = 4000,
            ReferenceYear = 2020,
            SourceId = 3,
            Notes = "Old population"
        };

        var request = new UpdatePopulationRecordRequest
        {
            Population = 5000,
            ReferenceYear = 2025,
            SourceId = null,
            Notes = null
        };

        _repository.Setup(x => x.GetByIdAsync(villageId, id)).ReturnsAsync(record);
        _repository.Setup(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, id)).ReturnsAsync(false);

        var result = await Create().UpdateAsync(villageId, id, request);

        Assert.NotNull(result);
        Assert.Equal(request.Population, result.Population);
        Assert.Equal(request.ReferenceYear, result.ReferenceYear);
        Assert.Null(result.SourceId);
        Assert.Null(result.Notes);

        Assert.Null(record.SourceId);
        Assert.Null(record.Notes);

        _repository.Verify(x => x.GetByIdAsync(villageId, id), Times.Exactly(2));
        _repository.Verify(x => x.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear, id), Times.Once);
        _repository.Verify(x => x.SourceExistsAsync(It.IsAny<int>()), Times.Never);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
        _villageRepository.VerifyNoOtherCalls();
    }


    [Fact]
    public async Task DeleteAsync_RecordDoesNotExist_ReturnsFalse()
    {
        int villageId = 1;
        int id = 2;

        _repository.Setup(x => x.GetByIdAsync(villageId, id)).ReturnsAsync((PopulationRecord?)null);

        var result = await Create().DeleteAsync(villageId, id);

        Assert.False(result);

        _repository.Verify(x => x.GetByIdAsync(villageId, id), Times.Once);
        _repository.Verify(x => x.DeleteAsync(It.IsAny<PopulationRecord>()), Times.Never);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
        _villageRepository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_RecordExists_DeletesSuccessfully()
    {
        int villageId = 1;
        int id = 2;

        var record = new PopulationRecord
        {
            Id = id,
            VillageId = villageId,
            Population = 5000,
            ReferenceYear = 2025
        };

        _repository.Setup(x => x.GetByIdAsync(villageId, id)).ReturnsAsync(record);
        _repository.Setup(x => x.DeleteAsync(record)).Returns(Task.CompletedTask);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().DeleteAsync(villageId, id);

        Assert.True(result);

        _repository.Verify(x => x.GetByIdAsync(villageId, id), Times.Once);
        _repository.Verify(x => x.DeleteAsync(record), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
        _villageRepository.VerifyNoOtherCalls();
    }


}
