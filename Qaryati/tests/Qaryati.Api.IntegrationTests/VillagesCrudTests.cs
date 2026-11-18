using System.Net;
using System.Net.Http.Json;
using Qaryati.Contracts.DTO.Requests.Geography;
using Qaryati.Contracts.DTO.Requests.VillageNames;
using Qaryati.Contracts.DTO.Requests.Villages;
using Qaryati.Contracts.DTO.Responses.Common;
using Qaryati.Contracts.DTO.Responses.Villages;
using Qaryati.Contracts.Enums.Villages;
using Qaryati.TestCommon;
using Xunit;

namespace Qaryati.Api.IntegrationTests;

[Collection("api")]
public class VillagesCrudTests : IntegrationTest
{
    private readonly HttpClient _anonymous;

    public VillagesCrudTests(QaryatiApiFactory factory) : base(factory)
    {
        _anonymous = factory.CreateClient();
    }

    [Fact]
    public async Task List_IsPublic_AndEmptyAtStart()
    {
        var response = await _anonymous.GetAsync("/api/v1/villages");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<PagedResponse<VillageResponse>>();
        Assert.Empty(body!.Items);
        Assert.Equal(1, body.Page);
        Assert.Equal(10, body.PageSize);
        Assert.Equal(0, body.TotalCount);
    }

    [Fact]
    public async Task Create_RequiresLogin()
    {
        var response = await _anonymous.PostAsJsonAsync("/api/v1/villages", new CreateVillageRequest
        {
            Name = "No Auth Village", Slug = "no-auth-village", Governorate = "Irbid"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Create_AsEditor_Returns201AndRoundTrips()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var slug = $"crud-create-{Guid.NewGuid():N}"[..30];

        var response = await editor.Client.PostAsJsonAsync("/api/v1/villages", new CreateVillageRequest
        {
            Name = "Created Village", Slug = slug, Governorate = "Ajloun", Description = "test"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<VillageResponse>();
        Assert.Equal("Created Village", body!.Name);
        Assert.Equal(slug, body.Slug);
        Assert.Equal("Ajloun", body.Governorate);
        Assert.True(body.CreatedAtUtc > DateTime.UtcNow.AddMinutes(-5));

        Assert.EndsWith($"/api/v1/Villages/{body.Id}", response.Headers.Location!.AbsolutePath);
    }

    [Fact]
    public async Task Create_AsAdmin_AlsoWorks()
    {
        var admin = await AuthSteps.AdminClientAsync(Factory);

        var response = await admin.PostAsJsonAsync("/api/v1/villages", new CreateVillageRequest
        {
            Name = "Admin Village", Slug = $"crud-admin-{Guid.NewGuid():N}"[..30], Governorate = "Irbid"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Create_InvalidSlug_Returns400WithFieldErrors()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");

        var response = await editor.Client.PostAsJsonAsync("/api/v1/villages", new CreateVillageRequest
        {
            Name = "Bad Slug", Slug = "Not A Slug", Governorate = "Irbid"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Slug", body);
    }

    [Fact]
    public async Task Create_DuplicateSlug_Returns500Problem()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var slug = $"crud-dup-{Guid.NewGuid():N}"[..30];
        await TestData.CreateVillageAsync(editor.Client, slug);

        var response = await editor.Client.PostAsJsonAsync("/api/v1/villages", new CreateVillageRequest
        {
            Name = "Second One", Slug = slug, Governorate = "Irbid"
        });

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task GetById_UnknownVillage_Returns404Problem()
    {
        var response = await _anonymous.GetAsync("/api/v1/villages/123456");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        var body = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        Assert.Equal(404, body.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task GetById_ReturnsTheCreatedVillage()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var created = await TestData.CreateVillageAsync(editor.Client);

        var response = await _anonymous.GetAsync($"/api/v1/villages/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<VillageResponse>();
        Assert.Equal(created.Id, body!.Id);
        Assert.Equal(created.Slug, body.Slug);
    }

    [Fact]
    public async Task Delete_RequiresAdmin()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);

        var response = await editor.Client.DeleteAsync($"/api/v1/villages/{village.Id}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Delete_AsAdmin_RemovesTheVillage()
    {
        var admin = await AuthSteps.AdminClientAsync(Factory);
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);

        var delete = await admin.DeleteAsync($"/api/v1/villages/{village.Id}");
        var get = await _anonymous.GetAsync($"/api/v1/villages/{village.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownVillage_Returns404()
    {
        var admin = await AuthSteps.AdminClientAsync(Factory);

        var response = await admin.DeleteAsync("/api/v1/villages/987654");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_CascadesToNamesAndLocations()
    {
        var admin = await AuthSteps.AdminClientAsync(Factory);
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);

        await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/names",
            new CreateVillageNameRequest { Name = "Old", Language = "ar", Type = VillageNameType.Former });
        await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/locations",
            new CreateVillageLocationRequest { Latitude = 32.1, Longitude = 35.7 });

        await admin.DeleteAsync($"/api/v1/villages/{village.Id}");

        var names = await _anonymous.GetAsync($"/api/v1/villages/{village.Id}/names");
        var locations = await _anonymous.GetAsync($"/api/v1/villages/{village.Id}/locations");
        Assert.Equal(HttpStatusCode.OK, names.StatusCode);
        Assert.Equal("[]", await names.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.NotFound, locations.StatusCode); 
    }

    [Fact]
    public async Task List_PaginatesAndCounts()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        for (var i = 0; i < 3; i++)
        {
            await TestData.CreateVillageAsync(editor.Client);
        }

        var page1 = await (await _anonymous.GetAsync("/api/v1/villages?page=1&pageSize=2"))
            .Content.ReadFromJsonAsync<PagedResponse<VillageResponse>>();
        var page2 = await (await _anonymous.GetAsync("/api/v1/villages?page=2&pageSize=2"))
            .Content.ReadFromJsonAsync<PagedResponse<VillageResponse>>();

        Assert.Equal(2, page1!.Items.Count);
        Assert.Equal(3, page1.TotalCount);
        Assert.Equal(2, page1.TotalPages);
        Assert.Single(page2!.Items);
    }

    [Fact]
    public async Task List_SortByNameDescending()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        await TestData.CreateVillageAsync(editor.Client, name: "Aaa Village");
        await TestData.CreateVillageAsync(editor.Client, name: "Zzz Village");

        var response = await (await _anonymous.GetAsync("/api/v1/villages?sortBy=Name&sortDirection=Desc"))
            .Content.ReadFromJsonAsync<PagedResponse<VillageResponse>>();

        Assert.Equal("Zzz Village", response!.Items[0].Name);
        Assert.Equal("Aaa Village", response.Items[1].Name);
    }

    [Fact]
    public async Task List_SearchIsCaseSensitive()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        await TestData.CreateVillageAsync(editor.Client, name: "Kafr Yuba");

        var exact = await (await _anonymous.GetAsync("/api/v1/villages?search=Yuba"))
            .Content.ReadFromJsonAsync<PagedResponse<VillageResponse>>();
        var lowercase = await (await _anonymous.GetAsync("/api/v1/villages?search=yuba"))
            .Content.ReadFromJsonAsync<PagedResponse<VillageResponse>>();

        Assert.Single(exact!.Items);
        Assert.Empty(lowercase!.Items);
    }

    [Fact]
    public async Task List_FiltersByGovernorate()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        await TestData.CreateVillageAsync(editor.Client, governorate: "Madaba");
        await TestData.CreateVillageAsync(editor.Client, governorate: "Salt");

        var response = await (await _anonymous.GetAsync("/api/v1/villages?governorate=Madaba"))
            .Content.ReadFromJsonAsync<PagedResponse<VillageResponse>>();

        Assert.Single(response!.Items);
        Assert.All(response.Items, v => Assert.Equal("Madaba", v.Governorate));
    }

    [Fact]
    public async Task List_InvalidPage_Returns400()
    {
        var response = await _anonymous.GetAsync("/api/v1/villages?page=0");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
