using Microsoft.AspNetCore.Mvc;
using Moq;
using Qaryati.Api.Controllers.Sources;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.Sources;
using Qaryati.Contracts.DTO.Responses.Sources;

namespace Qaryati.Api.IntegrationTests;

public class InformationSourcesTests
{
    private readonly Mock<IInformationSourceService> _service = new();

    private InformationSourcesController CreateController() => new(_service.Object);

    private static InformationSourceResponse Source(int id = 7, string title = "DoS Report") => new()
    {
        Id = id,
        Title = title,
        Publisher = "DoS",
        Url = "https://dos.gov.jo",
        AccessedAtUtc = DateTime.UtcNow
    };

    [Fact]
    public async Task Create_Returns201AndSetsAccessedAt()
    {
        var request = new CreateInformationSourceRequest
        {
            Title = "Village Survey",
            Publisher = "Ministry of Agriculture",
            Url = "https://example.gov.jo/survey",
            Notes = "checked twice"
        };
        var created = new InformationSourceResponse
        {
            Id = 11,
            Title = request.Title,
            Publisher = request.Publisher,
            Url = request.Url,
            Notes = request.Notes,
            AccessedAtUtc = DateTime.UtcNow
        };
        _service.Setup(s => s.CreateAsync(request)).ReturnsAsync(created);

        var result = await CreateController().Create(request);

        var response = Assert.IsType<CreatedAtActionResult>(result);
        var body = Assert.IsType<InformationSourceResponse>(response.Value);
        Assert.Equal("Village Survey", body.Title);
        Assert.Equal("Ministry of Agriculture", body.Publisher);
        Assert.True(body.AccessedAtUtc > DateTime.UtcNow.AddMinutes(-5));
        _service.Verify(s => s.CreateAsync(request), Times.Once);
        _service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Create_InvalidUrl_ServiceValidationErrorPropagates()
    {
        var request = new CreateInformationSourceRequest { Title = "Broken Link", Url = "not a url" };
        _service.Setup(s => s.CreateAsync(request))
            .ThrowsAsync(new ArgumentException("Invalid URL."));

        var error = await Assert.ThrowsAsync<ArgumentException>(
            () => CreateController().Create(request));

        Assert.Equal("Invalid URL.", error.Message);
        _service.Verify(s => s.CreateAsync(request), Times.Once);
    }

    [Fact]
    public async Task GetById_UnknownSource_Returns404()
    {
        _service.Setup(s => s.GetByIdAsync(654321)).ReturnsAsync((InformationSourceResponse?)null);

        var result = await CreateController().GetById(654321);

        Assert.IsType<NotFoundResult>(result);
        _service.Verify(s => s.GetByIdAsync(654321), Times.Once);
        _service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetById_ReturnsSourceFromService()
    {
        var source = Source();
        _service.Setup(s => s.GetByIdAsync(source.Id)).ReturnsAsync(source);

        var result = await CreateController().GetById(source.Id);

        var body = Assert.IsType<OkObjectResult>(result);
        Assert.Same(source, body.Value);
        _service.Verify(s => s.GetByIdAsync(source.Id), Times.Once);
        _service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task List_ReturnsEverythingTheServiceProvides()
    {
        var sources = new List<InformationSourceResponse> { Source(1, "Source A"), Source(2, "Source B") };
        _service.Setup(s => s.GetAllAsync()).ReturnsAsync(sources);

        var result = await CreateController().GetAll();

        var body = Assert.IsType<OkObjectResult>(result);
        var list = Assert.IsType<List<InformationSourceResponse>>(body.Value);
        Assert.Contains(list, s => s.Title == "Source A");
        Assert.Contains(list, s => s.Title == "Source B");
        _service.Verify(s => s.GetAllAsync(), Times.Once);
        _service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Update_ChangesTheFields()
    {
        var request = new UpdateInformationSourceRequest { Title = "Updated Title", Url = "https://example.org/new" };
        var updated = new InformationSourceResponse { Id = 7, Title = request.Title, Url = request.Url! };
        _service.Setup(s => s.UpdateAsync(7, request)).ReturnsAsync(updated);

        var result = await CreateController().Update(7, request);

        var body = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<InformationSourceResponse>(body.Value);
        Assert.Equal("Updated Title", response.Title);
        Assert.Equal("https://example.org/new", response.Url);
        _service.Verify(s => s.UpdateAsync(7, request), Times.Once);
        _service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Update_UnknownSource_Returns404()
    {
        var request = new UpdateInformationSourceRequest { Title = "Missing" };
        _service.Setup(s => s.UpdateAsync(987654, request)).ReturnsAsync((InformationSourceResponse?)null);

        var result = await CreateController().Update(987654, request);

        Assert.IsType<NotFoundResult>(result);
        _service.Verify(s => s.UpdateAsync(987654, request), Times.Once);
    }

    [Fact]
    public async Task Delete_UnusedSource_Returns204()
    {
        _service.Setup(s => s.DeleteAsync(7)).ReturnsAsync(true);

        var result = await CreateController().Delete(7);

        Assert.IsType<NoContentResult>(result);
        _service.Verify(s => s.DeleteAsync(7), Times.Once);
        _service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Delete_SourceInUse_Returns409()
    {
        _service.Setup(s => s.DeleteAsync(7))
            .ThrowsAsync(new InvalidOperationException("Source is being used by a village name."));

        var result = await CreateController().Delete(7);

        var conflict = Assert.IsType<ConflictObjectResult>(result);
        var message = conflict.Value?.GetType().GetProperty("message")?.GetValue(conflict.Value) as string;
        Assert.Contains("being used", message);
        _service.Verify(s => s.DeleteAsync(7), Times.Once);
    }

    [Fact]
    public async Task Delete_UnknownSource_Returns404()
    {
        _service.Setup(s => s.DeleteAsync(987654)).ReturnsAsync(false);

        var result = await CreateController().Delete(987654);

        Assert.IsType<NotFoundResult>(result);
        _service.Verify(s => s.DeleteAsync(987654), Times.Once);
    }
}
