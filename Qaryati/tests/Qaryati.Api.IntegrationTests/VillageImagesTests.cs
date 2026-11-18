using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Qaryati.Contracts.DTO.Responses.VillageImages;
using Qaryati.TestCommon;
using Xunit;

namespace Qaryati.Api.IntegrationTests;

[Collection("api")]
public class VillageImagesTests(QaryatiApiFactory factory) : IntegrationTest(factory)
{
    private static readonly byte[] PngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3, 4];

    private async Task<(HttpClient Client, int VillageId)> SetupAsync()
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var village = await TestData.CreateVillageAsync(editor.Client);
        return (editor.Client, village.Id);
    }

    private static MultipartFormDataContent FormContent(byte[] bytes, string fileName, string contentType, string title)
    {
        var content = new MultipartFormDataContent();
        var file = new ByteArrayContent(bytes);
        file.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        content.Add(file, "file", fileName);
        content.Add(new StringContent(title), "title");
        content.Add(new StringContent("north facade"), "description");
        return content;
    }

    [Fact]
    public async Task Upload_Returns201AndMetadata()
    {
        var (client, villageId) = await SetupAsync();

        var response = await client.PostAsync($"/api/v1/villages/{villageId}/images",
            FormContent(PngHeader, "village.png", "image/png", "Village square"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<VillageImageResponse>();
        Assert.Equal(villageId, body!.VillageId);
        Assert.Equal("Village square", body.Title);
        Assert.Equal("north facade", body.Description);
        Assert.Equal("image/png", body.ContentType);
        Assert.Equal(PngHeader.Length, body.FileSize);
        Assert.Equal($"/api/v1/villages/{villageId}/images/{body.Id}/file", body.FileUrl);
    }

    [Fact]
    public async Task Download_ReturnsTheSameBytes()
    {
        var (client, villageId) = await SetupAsync();
        var image = await (await client.PostAsync($"/api/v1/villages/{villageId}/images",
            FormContent(PngHeader, "village.png", "image/png", "Facade")))
            .Content.ReadFromJsonAsync<VillageImageResponse>();

        var response = await client.GetAsync(image!.FileUrl);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("image/png", response.Content.Headers.ContentType!.MediaType);
        Assert.Equal(PngHeader, await response.Content.ReadAsByteArrayAsync());
    }

    [Fact]
    public async Task Upload_RejectsUnsupportedExtension()
    {
        var (client, villageId) = await SetupAsync();

        var response = await client.PostAsync($"/api/v1/villages/{villageId}/images",
            FormContent([1, 2, 3], "notes.txt", "text/plain", "Not an image"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("JPG, PNG and WEBP", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Upload_RejectsMismatchedContentType()
    {
        var (client, villageId) = await SetupAsync();

        var response = await client.PostAsync($"/api/v1/villages/{villageId}/images",
            FormContent(PngHeader, "village.png", "image/jpeg", "Mismatch"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("content type", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Upload_RejectsFilesOver5Mb()
    {
        var (client, villageId) = await SetupAsync();
        var tooBig = new byte[5 * 1024 * 1024 + 1];

        var response = await client.PostAsync($"/api/v1/villages/{villageId}/images",
            FormContent(tooBig, "big.png", "image/png", "Too big"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("5 MB", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Upload_ForUnknownVillage_Returns404()
    {
        var (client, _) = await SetupAsync();

        var response = await client.PostAsync("/api/v1/villages/654321/images",
            FormContent(PngHeader, "village.png", "image/png", "Nowhere"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task List_ReturnsUploadedImages()
    {
        var (client, villageId) = await SetupAsync();
        await client.PostAsync($"/api/v1/villages/{villageId}/images", FormContent(PngHeader, "a.png", "image/png", "One"));
        await client.PostAsync($"/api/v1/villages/{villageId}/images", FormContent(PngHeader, "b.png", "image/png", "Two"));

        var response = await client.GetAsync($"/api/v1/villages/{villageId}/images");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<List<VillageImageResponse>>();
        Assert.Equal(2, body!.Count);
        Assert.Equal(["One", "Two"], body.Select(i => i.Title));
    }

    [Fact]
    public async Task Delete_RemovesRowAndFile()
    {
        var (client, villageId) = await SetupAsync();
        var filesBefore = Directory.GetFiles(Factory.ImageDirectory).Length;
        var image = await (await client.PostAsync($"/api/v1/villages/{villageId}/images",
            FormContent(PngHeader, "village.png", "image/png", "Doomed")))
            .Content.ReadFromJsonAsync<VillageImageResponse>();
        Assert.Equal(filesBefore + 1, Directory.GetFiles(Factory.ImageDirectory).Length);

        var delete = await client.DeleteAsync($"/api/v1/villages/{villageId}/images/{image!.Id}");
        var get = await client.GetAsync(image.FileUrl);

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal(filesBefore, Directory.GetFiles(Factory.ImageDirectory).Length);
    }
}
