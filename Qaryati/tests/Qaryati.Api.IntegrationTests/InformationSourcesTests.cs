using System.Net;
using System.Net.Http.Json;
using Qaryati.Contracts.DTO.Requests.Sources;
using Qaryati.Contracts.DTO.Requests.VillageNames;
using Qaryati.Contracts.DTO.Responses.Sources;
using Qaryati.Contracts.Enums.Villages;
using Qaryati.TestCommon;
using Xunit;

namespace Qaryati.Api.IntegrationTests;

[Collection("api")]
public class InformationSourcesTests : IntegrationTest
{
    private readonly HttpClient _anonymous;

    public InformationSourcesTests(QaryatiApiFactory factory) : base(factory)
    {
        _anonymous = factory.CreateClient();
    }

    private async Task<(HttpClient Client, InformationSourceResponse Source)> CreateSourceAsync(string title = "DoS Report")
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var response = await editor.Client.PostAsJsonAsync("/api/v1/informationsources",
            new CreateInformationSourceRequest { Title = title, Publisher = "DoS", Url = "https://dos.gov.jo" });
        return (editor.Client, (await response.Content.ReadFromJsonAsync<InformationSourceResponse>())!);
    }

    [Fact]
    public async Task Create_Returns201AndSetsAccessedAt()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");

        var response = await editor.Client.PostAsJsonAsync("/api/v1/informationsources",
            new CreateInformationSourceRequest
            {
                Title = "Village Survey",
                Publisher = "Ministry of Agriculture",
                Url = "https://example.gov.jo/survey",
                
                PublishedAtUtc = DateTime.SpecifyKind(new DateTime(2020, 5, 1), DateTimeKind.Utc),
                Notes = "checked twice"
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<InformationSourceResponse>();
        Assert.Equal("Village Survey", body!.Title);
        Assert.Equal("Ministry of Agriculture", body.Publisher);
        Assert.True(body.AccessedAtUtc > DateTime.UtcNow.AddMinutes(-5));
    }

    [Fact]
    public async Task Create_InvalidUrl_Returns400()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");

        var response = await editor.Client.PostAsJsonAsync("/api/v1/informationsources",
            new CreateInformationSourceRequest { Title = "Broken Link", Url = "not a url" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetById_UnknownSource_Returns404()
    {
        var response = await _anonymous.GetAsync("/api/v1/informationsources/654321");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ReturnsCreatedSource()
    {
        var (_, source) = await CreateSourceAsync();

        var response = await _anonymous.GetAsync($"/api/v1/informationsources/{source.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<InformationSourceResponse>();
        Assert.Equal(source.Title, body!.Title);
    }

    [Fact]
    public async Task List_ReturnsEverythingCreated()
    {
        await CreateSourceAsync("Source A");
        await CreateSourceAsync("Source B");

        var response = await _anonymous.GetAsync("/api/v1/informationsources");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<List<InformationSourceResponse>>();
        Assert.NotNull(body);
        Assert.Contains(body, s => s.Title == "Source A");
        Assert.Contains(body, s => s.Title == "Source B");
    }

    [Fact]
    public async Task Update_ChangesTheFields()
    {
        var (client, source) = await CreateSourceAsync();

        var response = await client.PutAsJsonAsync($"/api/v1/informationsources/{source.Id}",
            new UpdateInformationSourceRequest { Title = "Updated Title", Url = "https://example.org/new" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<InformationSourceResponse>();
        Assert.Equal("Updated Title", body!.Title);
        Assert.Equal("https://example.org/new", body.Url);
    }

    [Fact]
    public async Task Delete_UnusedSource_Returns204()
    {
        var (client, source) = await CreateSourceAsync();

        var delete = await client.DeleteAsync($"/api/v1/informationsources/{source.Id}");
        var get = await _anonymous.GetAsync($"/api/v1/informationsources/{source.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Delete_SourceInUse_Returns409()
    {
        
        var (client, source) = await CreateSourceAsync("Used Source");
        var village = await TestData.CreateVillageAsync(client);
        await client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/names",
            new CreateVillageNameRequest { Name = "Referencing Name", Language = "en", Type = VillageNameType.Alternative, SourceId = source.Id });

        var response = await client.DeleteAsync($"/api/v1/informationsources/{source.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains("being used", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Delete_UnknownSource_Returns404()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");

        var response = await editor.Client.DeleteAsync("/api/v1/informationsources/987654");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
