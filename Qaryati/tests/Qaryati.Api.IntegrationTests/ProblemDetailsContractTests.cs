using System.Net;
using System.Net.Http.Json;
using Qaryati.Contracts.DTO.Requests.Population;
using Qaryati.Contracts.DTO.Requests.Villages;
using Qaryati.TestCommon;
using Xunit;

namespace Qaryati.Api.IntegrationTests;


[Collection("api")]
public class ProblemDetailsContractTests : IntegrationTest
{
    private readonly HttpClient _anonymous;

    public ProblemDetailsContractTests(QaryatiApiFactory factory) : base(factory)
    {
        _anonymous = factory.CreateClient();
    }

    [Fact]
    public async Task UnknownEndpoint_Returns404WithEmptyBody()
    {
        var response = await _anonymous.GetAsync("/api/v1/definitely-not-a-thing");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task UnhandledError_ReturnsProblemDetailsWithTraceId()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var slug = $"problem-dup-{Guid.NewGuid():N}"[..30];
        await TestData.CreateVillageAsync(editor.Client, slug);

        var response = await editor.Client.PostAsJsonAsync("/api/v1/villages", new CreateVillageRequest
        {
            Name = "Dup", Slug = slug, Governorate = "Irbid"
        });

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);

        var body = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        Assert.Equal(500, body.GetProperty("status").GetInt32());
        Assert.Equal("Internal Server Error", body.GetProperty("title").GetString());
        Assert.Equal("/api/v1/villages", body.GetProperty("instance").GetString());
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()));
    }

    [Fact]
    public async Task DataAnnotationError_ReturnsValidationProblemDetails()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");

        var response = await editor.Client.PostAsJsonAsync("/api/v1/villages", new CreateVillageRequest
        {
            Name = "Bad Slug", Slug = "Upper Case", Governorate = "Irbid"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        Assert.True(body.TryGetProperty("errors", out var errors));
        Assert.True(errors.TryGetProperty("Slug", out _));
    }

    [Fact]
    public async Task FluentValidationError_ReturnsProblemWithValidationTitle()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);

        var response = await editor.Client.GetAsync(
            $"/api/v1/villages/{village.Id}/locations/1/route?OriginLatitude=95&OriginLongitude=35");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        Assert.Equal(400, body.GetProperty("status").GetInt32());
        Assert.Equal("Validation failed", body.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Conflict_ReturnsPlainJsonWithMessage()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);
        var url = $"/api/v1/villages/{village.Id}/population-records";
        await editor.Client.PostAsJsonAsync(url, new CreatePopulationRecordRequest { Population = 100, ReferenceYear = 2019 });

        var response = await editor.Client.PostAsJsonAsync(url, new CreatePopulationRecordRequest { Population = 120, ReferenceYear = 2019 });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType!.MediaType);
        var body = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        Assert.Contains("already exists", body.GetProperty("message").GetString());
    }
}
