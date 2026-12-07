using Microsoft.AspNetCore.Mvc;
using Moq;
using Qaryati.Api.Controllers.Population;
using Qaryati.Application.Population.Interfaces;
using Qaryati.Contracts.DTO.Requests.Population;
using Qaryati.Contracts.DTO.Responses.Population;

namespace Qaryati.Api.IntegrationTests;

public class PopulationRecordsTests
{
    private const int VillageId = 42;

    private readonly Mock<IPopulationRecordService> _service = new();

    private PopulationRecordsController CreateController() => new(_service.Object);

    private static PopulationRecordResponse Record(int id = 1, int year = 2019) => new()
    {
        Id = id,
        VillageId = VillageId,
        Population = 2345,
        ReferenceYear = year,
        SourceId = 5,
        SourceTitle = "Department of Statistics"
    };

    [Fact]
    public async Task Create_Returns201WithSourceTitle()
    {
        var request = new CreatePopulationRecordRequest
        {
            Population = 2345,
            ReferenceYear = 2019,
            SourceId = 5,
            Notes = "census"
        };
        var created = Record();
        _service.Setup(s => s.CreateAsync(VillageId, request)).ReturnsAsync(created);

        var result = await CreateController().Create(VillageId, request);

        var response = Assert.IsType<CreatedAtActionResult>(result);
        var body = Assert.IsType<PopulationRecordResponse>(response.Value);
        Assert.Equal(2345, body.Population);
        Assert.Equal(2019, body.ReferenceYear);
        Assert.Equal(5, body.SourceId);
        Assert.Equal("Department of Statistics", body.SourceTitle);
        _service.Verify(s => s.CreateAsync(VillageId, request), Times.Once);
        _service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Create_ForUnknownVillage_Returns404()
    {
        var request = new CreatePopulationRecordRequest { Population = 100, ReferenceYear = 2019 };
        _service.Setup(s => s.CreateAsync(VillageId, request)).ReturnsAsync((PopulationRecordResponse?)null);

        var result = await CreateController().Create(VillageId, request);

        Assert.IsType<NotFoundResult>(result);
        _service.Verify(s => s.CreateAsync(VillageId, request), Times.Once);
    }

    [Fact]
    public async Task Create_DuplicateYear_Returns409WithMessage()
    {
        var request = new CreatePopulationRecordRequest { Population = 1200, ReferenceYear = 2015 };
        _service.Setup(s => s.CreateAsync(VillageId, request))
            .ThrowsAsync(new InvalidOperationException("A record for 2015 already exists."));

        var result = await CreateController().Create(VillageId, request);

        var conflict = Assert.IsType<ConflictObjectResult>(result);
        var message = conflict.Value?.GetType().GetProperty("message")?.GetValue(conflict.Value) as string;
        Assert.Contains("already exists", message);
        _service.Verify(s => s.CreateAsync(VillageId, request), Times.Once);
    }

    [Theory]
    [InlineData(987654, "Source does not exist.", "does not exist")]
    [InlineData(3000, "ReferenceYear must be in the past.", "ReferenceYear")]
    public async Task Create_InvalidRequest_Returns400WithMessage(int sourceId, string error, string expected)
    {
        var request = new CreatePopulationRecordRequest
        {
            Population = 100,
            ReferenceYear = sourceId == 3000 ? 3000 : 2019,
            SourceId = sourceId
        };
        _service.Setup(s => s.CreateAsync(VillageId, request)).ThrowsAsync(new ArgumentException(error));

        var result = await CreateController().Create(VillageId, request);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var message = badRequest.Value?.GetType().GetProperty("message")?.GetValue(badRequest.Value) as string;
        Assert.Contains(expected, message);
        _service.Verify(s => s.CreateAsync(VillageId, request), Times.Once);
    }

    [Fact]
    public async Task Update_ChangesPopulation_AndChecksYearConflicts()
    {
        var request = new UpdatePopulationRecordRequest { Population = 1234, ReferenceYear = 2011 };
        var updated = new PopulationRecordResponse { Id = 1, VillageId = VillageId, Population = 1234, ReferenceYear = 2011 };
        _service.SetupSequence(s => s.UpdateAsync(VillageId, 1, It.IsAny<UpdatePopulationRecordRequest>()))
            .ReturnsAsync(updated)
            .ThrowsAsync(new InvalidOperationException("A record for 2011 already exists."));

        var ok = await CreateController().Update(VillageId, 1, request);
        var conflict = await CreateController().Update(VillageId, 1, request);

        var body = Assert.IsType<OkObjectResult>(ok);
        Assert.Equal(1234, Assert.IsType<PopulationRecordResponse>(body.Value).Population);
        Assert.IsType<ConflictObjectResult>(conflict);
        _service.Verify(s => s.UpdateAsync(VillageId, 1, request), Times.Exactly(2));
    }

    [Fact]
    public async Task GetByVillage_ListsRecordsOrderedByYear()
    {
        var records = new List<PopulationRecordResponse>
        {
            Record(1, 1994), Record(2, 2004), Record(3, 2015)
        };
        _service.Setup(s => s.GetByVillageAsync(VillageId)).ReturnsAsync(records);

        var result = await CreateController().GetByVillage(VillageId);

        var body = Assert.IsType<OkObjectResult>(result);
        var list = Assert.IsType<List<PopulationRecordResponse>>(body.Value);
        Assert.Equal([1994, 2004, 2015], list.Select(r => r.ReferenceYear));
        Assert.Equal("Department of Statistics", list[0].SourceTitle);
        _service.Verify(s => s.GetByVillageAsync(VillageId), Times.Once);
        _service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Delete_RemovesTheRecord()
    {
        _service.SetupSequence(s => s.DeleteAsync(VillageId, 1))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        var controller = CreateController();
        var delete = await controller.Delete(VillageId, 1);
        var get = await controller.GetById(VillageId, 1);

        Assert.IsType<NoContentResult>(delete);
        Assert.IsType<NotFoundResult>(get);
        _service.Verify(s => s.DeleteAsync(VillageId, 1), Times.Once);
        _service.Verify(s => s.GetByIdAsync(VillageId, 1), Times.Once);
    }
}
