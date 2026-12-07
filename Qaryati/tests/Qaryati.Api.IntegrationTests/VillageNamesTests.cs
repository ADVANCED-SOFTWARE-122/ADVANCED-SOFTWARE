using Microsoft.AspNetCore.Mvc;
using Moq;
using Qaryati.Api.Controllers.Villages;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.VillageNames;
using Qaryati.Contracts.DTO.Responses.VillageNames;
using Qaryati.Contracts.Enums.Villages;

namespace Qaryati.Api.IntegrationTests;

public class VillageNamesTests
{
    private const int VillageId = 15;

    private readonly Mock<IVillageNameService> _service = new();

    private VillageNamesController CreateController() => new(_service.Object);

    private static VillageNameResponse Name(int id = 1, string name = "البيرة") => new()
    {
        Id = id,
        VillageId = VillageId,
        Name = name,
        Language = "ar",
        Type = VillageNameType.Alternative
    };

    [Fact]
    public async Task Create_Returns201AndRoundTrips()
    {
        var request = new CreateVillageNameRequest
        {
            Name = "البيرة",
            Language = "ar",
            Type = VillageNameType.Alternative
        };
        var created = Name();
        _service.Setup(s => s.CreateAsync(VillageId, request)).ReturnsAsync(created);
        _service.Setup(s => s.GetByIdAsync(created.Id)).ReturnsAsync(created);

        var controller = CreateController();
        var create = await controller.Create(VillageId, request);
        var single = await controller.GetById(VillageId, created.Id);

        var response = Assert.IsType<VillageNameResponse>(Assert.IsType<CreatedAtActionResult>(create.Result!).Value);
        Assert.Equal(VillageId, response.VillageId);
        Assert.Equal("البيرة", response.Name);
        Assert.Equal("ar", response.Language);
        Assert.Equal(VillageNameType.Alternative, response.Type);
        Assert.IsType<OkObjectResult>(single.Result!);
        _service.Verify(s => s.CreateAsync(VillageId, request), Times.Once);
        _service.Verify(s => s.GetByIdAsync(created.Id), Times.Once);
    }

    [Fact]
    public async Task Create_CanReferenceAnInformationSource()
    {
        var request = new CreateVillageNameRequest
        {
            Name = "Historical Name",
            Language = "en",
            Type = VillageNameType.Historical,
            SourceId = 9
        };
        var created = new VillageNameResponse
        {
            Id = 2,
            VillageId = VillageId,
            Name = request.Name,
            Language = "en",
            Type = VillageNameType.Historical,
            SourceId = 9
        };
        _service.Setup(s => s.CreateAsync(VillageId, request)).ReturnsAsync(created);

        var result = await CreateController().Create(VillageId, request);

        var body = Assert.IsType<VillageNameResponse>(Assert.IsType<CreatedAtActionResult>(result.Result!).Value);
        Assert.Equal(9, body.SourceId);
        _service.Verify(s => s.CreateAsync(VillageId, request), Times.Once);
    }

    [Fact]
    public async Task Create_ForUnknownVillage_PropagatesServiceError()
    {
        var request = new CreateVillageNameRequest
        {
            Name = "Orphan",
            Language = "en",
            Type = VillageNameType.Other
        };
        _service.Setup(s => s.CreateAsync(654321, request))
            .ThrowsAsync(new VillageNotFoundException(654321));

        var error = await Assert.ThrowsAsync<VillageNotFoundException>(
            () => CreateController().Create(654321, request));

        Assert.Contains("654321", error.Message);
        _service.Verify(s => s.CreateAsync(654321, request), Times.Once);
    }

    [Fact]
    public async Task List_ReturnsCreatedNames()
    {
        var names = new List<VillageNameResponse> { Name(1, "First"), Name(2, "Second") };
        _service.Setup(s => s.GetAllAsync(VillageId)).ReturnsAsync(names);

        var result = await CreateController().GetAll(VillageId);

        var body = Assert.IsType<List<VillageNameResponse>>(Assert.IsType<OkObjectResult>(result.Result!).Value);
        Assert.Equal(2, body.Count);
        _service.Verify(s => s.GetAllAsync(VillageId), Times.Once);
        _service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetById_NameOfAnotherVillage_Returns404()
    {
        var name = Name();
        _service.Setup(s => s.GetByIdAsync(name.Id)).ReturnsAsync(name);

        var result = await CreateController().GetById(VillageId + 1, name.Id);

        Assert.IsType<NotFoundResult>(result.Result);
        _service.Verify(s => s.GetByIdAsync(name.Id), Times.Once);
    }

    [Fact]
    public async Task Update_ChangesNameFields()
    {
        var request = new UpdateVillageNameRequest
        {
            Name = "After",
            Language = "ar",
            Type = VillageNameType.Former
        };
        var existing = Name(1, "Before");
        var updated = new VillageNameResponse
        {
            Id = existing.Id,
            VillageId = VillageId,
            Name = "After",
            Language = "ar",
            Type = VillageNameType.Former
        };
        _service.Setup(s => s.GetByIdAsync(existing.Id)).ReturnsAsync(existing);
        _service.Setup(s => s.UpdateAsync(existing.Id, request)).ReturnsAsync(updated);

        var result = await CreateController().Update(VillageId, existing.Id, request);

        var body = Assert.IsType<VillageNameResponse>(Assert.IsType<OkObjectResult>(result.Result!).Value);
        Assert.Equal("After", body.Name);
        Assert.Equal("ar", body.Language);
        Assert.Equal(VillageNameType.Former, body.Type);
        _service.Verify(s => s.GetByIdAsync(existing.Id), Times.Once);
        _service.Verify(s => s.UpdateAsync(existing.Id, request), Times.Once);
    }

    [Fact]
    public async Task Delete_RemovesTheName()
    {
        var name = Name();
        _service.Setup(s => s.GetByIdAsync(name.Id)).ReturnsAsync(name);
        _service.SetupSequence(s => s.DeleteAsync(name.Id)).ReturnsAsync(true).ReturnsAsync(false);

        var controller = CreateController();
        var delete = await controller.Delete(VillageId, name.Id);
        var second = await controller.Delete(VillageId, name.Id);

        Assert.IsType<NoContentResult>(delete);
        Assert.IsType<NotFoundResult>(second);
        _service.Verify(s => s.DeleteAsync(name.Id), Times.Exactly(2));
    }
}
