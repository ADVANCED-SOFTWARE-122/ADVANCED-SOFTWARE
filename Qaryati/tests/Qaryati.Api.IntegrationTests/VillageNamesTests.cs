using System.Net;
using System.Net.Http.Json;
using Qaryati.Contracts.DTO.Requests.Sources;
using Qaryati.Contracts.DTO.Requests.VillageNames;
using Qaryati.Contracts.DTO.Responses.Sources;
using Qaryati.Contracts.DTO.Responses.VillageNames;
using Qaryati.Contracts.Enums.Villages;
using Qaryati.TestCommon;
using Xunit;

namespace Qaryati.Api.IntegrationTests;

[Collection("api")]
public class VillageNamesTests : IntegrationTest
{
    private readonly HttpClient _anonymous;

    public VillageNamesTests(QaryatiApiFactory factory) : base(factory)
    {
        _anonymous = factory.CreateClient();
    }

    [Fact]
    public async Task Create_Returns201AndRoundTrips()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);

        var response = await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/names",
            new CreateVillageNameRequest { Name = "البيرة", Language = "ar", Type = VillageNameType.Alternative });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<VillageNameResponse>();
        Assert.Equal(village.Id, body!.VillageId);
        Assert.Equal("البيرة", body.Name);
        Assert.Equal("ar", body.Language);
        Assert.Equal(VillageNameType.Alternative, body.Type);

        var single = await _anonymous.GetAsync($"/api/v1/villages/{village.Id}/names/{body.Id}");
        Assert.Equal(HttpStatusCode.OK, single.StatusCode);
    }

    [Fact]
    public async Task Create_CanReferenceAnInformationSource()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);
        var source = await (await editor.Client.PostAsJsonAsync("/api/v1/informationsources",
            new CreateInformationSourceRequest { Title = "JPS 1994" })).Content.ReadFromJsonAsync<InformationSourceResponse>();

        var response = await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/names",
            new CreateVillageNameRequest { Name = "Historical Name", Language = "en", Type = VillageNameType.Historical, SourceId = source!.Id });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<VillageNameResponse>();
        Assert.Equal(source.Id, body!.SourceId);
    }

    [Fact]
    public async Task Create_ForUnknownVillage_Returns500Problem()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");

        var response = await editor.Client.PostAsJsonAsync("/api/v1/villages/654321/names",
            new CreateVillageNameRequest { Name = "Orphan", Language = "en", Type = VillageNameType.Other });

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task List_ReturnsCreatedNames()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);
        foreach (var name in new[] { "First", "Second" })
        {
            await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/names",
                new CreateVillageNameRequest { Name = name, Language = "en", Type = VillageNameType.Alternative });
        }

        var response = await _anonymous.GetAsync($"/api/v1/villages/{village.Id}/names");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<List<VillageNameResponse>>();
        Assert.Equal(2, body!.Count);
    }

    [Fact]
    public async Task GetById_NameOfAnotherVillage_Returns404()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);
        var other = await TestData.CreateVillageAsync(editor.Client);
        var name = await (await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/names",
            new CreateVillageNameRequest { Name = "Mine", Language = "en", Type = VillageNameType.Alternative }))
            .Content.ReadFromJsonAsync<VillageNameResponse>();

        var response = await _anonymous.GetAsync($"/api/v1/villages/{other.Id}/names/{name!.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesNameFields()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);
        var name = await (await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/names",
            new CreateVillageNameRequest { Name = "Before", Language = "en", Type = VillageNameType.Alternative }))
            .Content.ReadFromJsonAsync<VillageNameResponse>();

        var response = await editor.Client.PutAsJsonAsync($"/api/v1/villages/{village.Id}/names/{name!.Id}",
            new UpdateVillageNameRequest { Name = "After", Language = "ar", Type = VillageNameType.Former });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<VillageNameResponse>();
        Assert.Equal("After", body!.Name);
        Assert.Equal("ar", body.Language);
        Assert.Equal(VillageNameType.Former, body.Type);
    }

    [Fact]
    public async Task Delete_RemovesTheName()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);
        var name = await (await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/names",
            new CreateVillageNameRequest { Name = "Doomed", Language = "en", Type = VillageNameType.Alternative }))
            .Content.ReadFromJsonAsync<VillageNameResponse>();

        var delete = await editor.Client.DeleteAsync($"/api/v1/villages/{village.Id}/names/{name!.Id}");
        var get = await _anonymous.GetAsync($"/api/v1/villages/{village.Id}/names/{name.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }
}
