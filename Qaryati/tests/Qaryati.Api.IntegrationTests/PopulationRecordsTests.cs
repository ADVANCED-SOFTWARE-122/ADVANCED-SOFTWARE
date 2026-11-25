using System.Net;
using System.Net.Http.Json;
using Qaryati.Contracts.DTO.Requests.Population;
using Qaryati.Contracts.DTO.Requests.Sources;
using Qaryati.Contracts.DTO.Responses.Population;
using Qaryati.Contracts.DTO.Responses.Sources;
using Qaryati.TestCommon;
using Xunit;

namespace Qaryati.Api.IntegrationTests;

[Collection("api")]
public class PopulationRecordsTests : IntegrationTest
{
    private readonly HttpClient _anonymous;

    public PopulationRecordsTests(QaryatiApiFactory factory) : base(factory)
    {
        _anonymous = factory.CreateClient();
    }

    private async Task<(Qaryati.Contracts.DTO.Responses.Villages.VillageResponse Village, int SourceId)> SetupAsync()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);
        var source = await (await editor.Client.PostAsJsonAsync("/api/v1/informationsources",
            new CreateInformationSourceRequest { Title = "Department of Statistics" }))
            .Content.ReadFromJsonAsync<InformationSourceResponse>();

        return (village, source!.Id);
    }

    [Fact]
    public async Task Create_Returns201WithSourceTitle()
    {
        var (village, sourceId) = await SetupAsync();
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");

        var response = await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/population-records",
            new CreatePopulationRecordRequest { Population = 2345, ReferenceYear = 2019, SourceId = sourceId, Notes = "census" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<PopulationRecordResponse>();
        Assert.Equal(2345, body!.Population);
        Assert.Equal(2019, body.ReferenceYear);
        Assert.Equal(sourceId, body.SourceId);
        Assert.Equal("Department of Statistics", body.SourceTitle);
    }

    [Fact]
    public async Task Create_ForUnknownVillage_Returns404()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");

        var response = await editor.Client.PostAsJsonAsync("/api/v1/villages/654321/population-records",
            new CreatePopulationRecordRequest { Population = 100, ReferenceYear = 2019 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_DuplicateYear_Returns409WithMessage()
    {
        var (village, _) = await SetupAsync();
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/population-records",
            new CreatePopulationRecordRequest { Population = 1000, ReferenceYear = 2015 });

        var response = await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/population-records",
            new CreatePopulationRecordRequest { Population = 1200, ReferenceYear = 2015 });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("already exists", body);
    }

    [Fact]
    public async Task Create_UnknownSource_Returns400WithMessage()
    {
        var (village, _) = await SetupAsync();
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");

        var response = await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/population-records",
            new CreatePopulationRecordRequest { Population = 100, ReferenceYear = 2019, SourceId = 987654 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("source does not exist", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Create_YearOutOfRange_Returns400()
    {
        var (village, _) = await SetupAsync();
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");

        var response = await editor.Client.PostAsJsonAsync($"/api/v1/villages/{village.Id}/population-records",
            new CreatePopulationRecordRequest { Population = 100, ReferenceYear = 3000 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("ReferenceYear", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Update_ChangesPopulation_AndChecksYearConflicts()
    {
        var (village, _) = await SetupAsync();
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var baseUrl = $"/api/v1/villages/{village.Id}/population-records";
        var first = await (await editor.Client.PostAsJsonAsync(baseUrl,
            new CreatePopulationRecordRequest { Population = 1000, ReferenceYear = 2010 }))
            .Content.ReadFromJsonAsync<PopulationRecordResponse>();
        await editor.Client.PostAsJsonAsync(baseUrl,
            new CreatePopulationRecordRequest { Population = 1500, ReferenceYear = 2011 });

        var ok = await editor.Client.PutAsJsonAsync($"{baseUrl}/{first!.Id}",
            new UpdatePopulationRecordRequest { Population = 1234, ReferenceYear = 2010 });
        var conflict = await editor.Client.PutAsJsonAsync($"{baseUrl}/{first.Id}",
            new UpdatePopulationRecordRequest { Population = 1234, ReferenceYear = 2011 });

        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        var body = await ok.Content.ReadFromJsonAsync<PopulationRecordResponse>();
        Assert.Equal(1234, body!.Population);
        Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);
    }

    [Fact]
    public async Task GetByVillage_ListsRecordsOrderedByYear()
    {
        var (village, sourceId) = await SetupAsync();
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var baseUrl = $"/api/v1/villages/{village.Id}/population-records";
        await editor.Client.PostAsJsonAsync(baseUrl, new CreatePopulationRecordRequest { Population = 800, ReferenceYear = 1994, SourceId = sourceId });
        await editor.Client.PostAsJsonAsync(baseUrl, new CreatePopulationRecordRequest { Population = 950, ReferenceYear = 2004 });
        await editor.Client.PostAsJsonAsync(baseUrl, new CreatePopulationRecordRequest { Population = 1100, ReferenceYear = 2015 });

        var response = await _anonymous.GetAsync(baseUrl);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<List<PopulationRecordResponse>>();
        Assert.NotNull(body);
        Assert.Equal([1994, 2004, 2015], body.Select(r => r.ReferenceYear));
        Assert.Equal("Department of Statistics", body[0].SourceTitle);
    }

    [Fact]
    public async Task Delete_RemovesTheRecord()
    {
        var (village, _) = await SetupAsync();
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var baseUrl = $"/api/v1/villages/{village.Id}/population-records";
        var record = await (await editor.Client.PostAsJsonAsync(baseUrl,
            new CreatePopulationRecordRequest { Population = 700, ReferenceYear = 1981 }))
            .Content.ReadFromJsonAsync<PopulationRecordResponse>();

        var delete = await editor.Client.DeleteAsync($"{baseUrl}/{record!.Id}");
        var get = await _anonymous.GetAsync($"{baseUrl}/{record.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }
}
