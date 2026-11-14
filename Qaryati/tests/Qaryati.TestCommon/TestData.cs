using System.Net;
using System.Net.Http.Json;
using Qaryati.Contracts.DTO.Requests.Villages;
using Qaryati.Contracts.DTO.Responses.Villages;
using Xunit;

namespace Qaryati.TestCommon;

// villages are the root of everything else, most tests start by creating one
public static class TestData
{
    public static async Task<VillageResponse> CreateVillageAsync(
        HttpClient client, string? slug = null, string? name = null, string? governorate = "Irbid")
    {
        slug ??= $"village-{Guid.NewGuid():N}"[..30];
        name ??= "Village " + slug;

        var response = await client.PostAsJsonAsync("/api/v1/villages", new CreateVillageRequest
        {
            Name = name,
            Slug = slug,
            Governorate = governorate,
            Description = "created by the integration tests"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<VillageResponse>())!;
    }
}
