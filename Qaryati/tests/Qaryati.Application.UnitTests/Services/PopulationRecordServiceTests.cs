
using Moq;
using Xunit;
using Qaryati.Application.Population.Classes;
using Qaryati.Application.Population.Interfaces;
using Qaryati.Application.Population.Mappers;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Domain.Population;
using Qaryati.Domain.Villages;
using Qaryati.Domain.Sources;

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


}
