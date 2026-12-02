using System.Text;
using System.Text.Json;
using Qaryati.Application.Imports;
using Qaryati.Contracts.DTO.Requests.Imports;
using Qaryati.Contracts.Enums.Imports;
using Qaryati.Infrastructure.Imports;
using Xunit;

namespace Qaryati.Infrastructure.IntegrationTests.Imports;

public class JsonImportParserTests
{
    private readonly JsonImportParser _parser;

    public JsonImportParserTests()
    {
        _parser = new JsonImportParser();
    }

    private async Task<List<ImportRow<T>>> ParseJsonAsync<T>(string content, CancellationToken cancellationToken = default) where T : class
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        var rows = new List<ImportRow<T>>();

        await foreach (var row in _parser.ParseAsync<T>(stream, cancellationToken))
        {
            rows.Add(row);
        }

        return rows;
    }

    [Fact]
    public void Format_ShouldReturnJson()
    {
        Assert.Equal(ImportFormat.Json, _parser.Format);
    }

    [Fact]
    public async Task ParseAsync_ValidVillage_ShouldReturnCorrectData()
    {
        var content = """[{"Name":"Nablus","Slug":"nablus","Governorate":"Nablus","Description":"Village description"}]""";

        var result = await ParseJsonAsync<VillageImportRequest>(content);

        var row = Assert.Single(result);

        Assert.NotNull(row.Data);
        Assert.Null(row.Error);
        Assert.Equal("Nablus", row.Data.Name);
        Assert.Equal("nablus", row.Data.Slug);
        Assert.Equal("Nablus", row.Data.Governorate);
        Assert.Equal("Village description", row.Data.Description);
    }

    [Fact]
    public async Task ParseAsync_MultipleVillages_ShouldReturnAllRecords()
    {
        var content = """[{"Name":"Nablus","Slug":"nablus","Governorate":"Nablus"},{"Name":"Jenin","Slug":"jenin","Governorate":"Jenin"},{"Name":"Ramallah","Slug":"ramallah","Governorate":"Ramallah"}]""";

        var result = await ParseJsonAsync<VillageImportRequest>(content);

        Assert.Equal(3, result.Count);
        Assert.All(result, x => Assert.NotNull(x.Data));
        Assert.All(result, x => Assert.Null(x.Error));
        Assert.Equal("nablus", result[0].Data!.Slug);
        Assert.Equal("jenin", result[1].Data!.Slug);
        Assert.Equal("ramallah", result[2].Data!.Slug);
    }

    [Fact]
    public async Task ParseAsync_ValidPopulationRecord_ShouldReturnCorrectData()
    {
        var content = """[{"VillageSlug":"nablus","Population":1000,"ReferenceYear":2020,"SourceId":1,"Notes":"Population notes"}]""";

        var result = await ParseJsonAsync<PopulationImportRequest>(content);

        var row = Assert.Single(result);

        Assert.NotNull(row.Data);
        Assert.Null(row.Error);
        Assert.Equal("nablus", row.Data.VillageSlug);
        Assert.Equal(1000, row.Data.Population);
        Assert.Equal(2020, row.Data.ReferenceYear);
        Assert.Equal(1, row.Data.SourceId);
        Assert.Equal("Population notes", row.Data.Notes);
    }

    [Fact]
    public async Task ParseAsync_EmptyArray_ShouldReturnNoRecords()
    {
        var result = await ParseJsonAsync<VillageImportRequest>("[]");

        Assert.Empty(result);
    }

    [Fact]
    public async Task ParseAsync_EmptyFile_ShouldThrowJsonException()
    {
        await Assert.ThrowsAsync<JsonException>(() => ParseJsonAsync<VillageImportRequest>(""));
    }

    [Fact]
    public async Task ParseAsync_LowercaseProperties_ShouldReturnCorrectData()
    {
        var content = """[{"name":"Nablus","slug":"nablus","governorate":"Nablus","description":"Description"}]""";

        var result = await ParseJsonAsync<VillageImportRequest>(content);

        var row = Assert.Single(result);

        Assert.NotNull(row.Data);
        Assert.Null(row.Error);
        Assert.Equal("Nablus", row.Data.Name);
        Assert.Equal("nablus", row.Data.Slug);
        Assert.Equal("Nablus", row.Data.Governorate);
        Assert.Equal("Description", row.Data.Description);
    }

    [Fact]
    public async Task ParseAsync_UppercaseProperties_ShouldReturnCorrectData()
    {
        var content = """[{"NAME":"Nablus","SLUG":"nablus","GOVERNORATE":"Nablus","DESCRIPTION":"Description"}]""";

        var result = await ParseJsonAsync<VillageImportRequest>(content);

        var row = Assert.Single(result);

        Assert.NotNull(row.Data);
        Assert.Null(row.Error);
        Assert.Equal("Nablus", row.Data.Name);
        Assert.Equal("nablus", row.Data.Slug);
        Assert.Equal("Nablus", row.Data.Governorate);
        Assert.Equal("Description", row.Data.Description);
    }

    [Fact]
    public async Task ParseAsync_MissingProperties_ShouldReturnNullValues()
    {
        var content = """[{"Name":"Nablus"}]""";

        var result = await ParseJsonAsync<VillageImportRequest>(content);

        var row = Assert.Single(result);

        Assert.NotNull(row.Data);
        Assert.Null(row.Error);
        Assert.Equal("Nablus", row.Data.Name);
        Assert.Null(row.Data.Slug);
        Assert.Null(row.Data.Governorate);
        Assert.Null(row.Data.Description);
    }

    [Fact]
    public async Task ParseAsync_OptionalNullValues_ShouldParseSuccessfully()
    {
        var content = """[{"VillageSlug":"nablus","Population":1000,"ReferenceYear":2020,"SourceId":null,"Notes":null}]""";

        var result = await ParseJsonAsync<PopulationImportRequest>(content);

        var row = Assert.Single(result);

        Assert.NotNull(row.Data);
        Assert.Null(row.Error);
        Assert.Null(row.Data.SourceId);
        Assert.Null(row.Data.Notes);
    }

    [Fact]
    public async Task ParseAsync_InvalidPopulationType_ShouldReturnError()
    {
        var content = """[{"VillageSlug":"nablus","Population":"abc","ReferenceYear":2020}]""";

        var result = await ParseJsonAsync<PopulationImportRequest>(content);

        var row = Assert.Single(result);

        Assert.Null(row.Data);
        Assert.Equal("Invalid record format.", row.Error);
    }

    [Fact]
    public async Task ParseAsync_InvalidReferenceYearType_ShouldReturnError()
    {
        var content = """[{"VillageSlug":"nablus","Population":1000,"ReferenceYear":"abc"}]""";

        var result = await ParseJsonAsync<PopulationImportRequest>(content);

        var row = Assert.Single(result);

        Assert.Null(row.Data);
        Assert.Equal("Invalid record format.", row.Error);
    }

    [Fact]
    public async Task ParseAsync_InvalidSourceIdType_ShouldReturnError()
    {
        var content = """[{"VillageSlug":"nablus","Population":1000,"ReferenceYear":2020,"SourceId":"abc"}]""";

        var result = await ParseJsonAsync<PopulationImportRequest>(content);

        var row = Assert.Single(result);

        Assert.Null(row.Data);
        Assert.Equal("Invalid record format.", row.Error);
    }

    [Fact]
    public async Task ParseAsync_NullRecord_ShouldReturnError()
    {
        var content = "[null]";

        var result = await ParseJsonAsync<VillageImportRequest>(content);

        var row = Assert.Single(result);

        Assert.Null(row.Data);
        Assert.Equal("Record cannot be null.", row.Error);
    }

    [Fact]
    public async Task ParseAsync_PrimitiveValue_ShouldReturnError()
    {
        var content = "[123]";

        var result = await ParseJsonAsync<VillageImportRequest>(content);

        var row = Assert.Single(result);

        Assert.Null(row.Data);
        Assert.Equal("Invalid record format.", row.Error);
    }

    [Fact]
    public async Task ParseAsync_InvalidAndValidRecords_ShouldContinueParsing()
    {
        var content = """[{"VillageSlug":"nablus","Population":"abc","ReferenceYear":2020},{"VillageSlug":"jenin","Population":2000,"ReferenceYear":2021}]""";

        var result = await ParseJsonAsync<PopulationImportRequest>(content);

        Assert.Equal(2, result.Count);
        Assert.Null(result[0].Data);
        Assert.Equal("Invalid record format.", result[0].Error);
        Assert.NotNull(result[1].Data);
        Assert.Null(result[1].Error);
        Assert.Equal("jenin", result[1].Data!.VillageSlug);
        Assert.Equal(2000, result[1].Data!.Population);
    }

    [Fact]
    public async Task ParseAsync_MalformedJson_ShouldThrowJsonException()
    {
        var content = """[{"Name":"Nablus","Slug":}]""";

        await Assert.ThrowsAsync<JsonException>(() => ParseJsonAsync<VillageImportRequest>(content));
    }

    [Fact]
    public async Task ParseAsync_ObjectInsteadOfArray_ShouldThrowJsonException()
    {
        var content = """{"Name":"Nablus","Slug":"nablus","Governorate":"Nablus"}""";

        await Assert.ThrowsAsync<JsonException>(() => ParseJsonAsync<VillageImportRequest>(content));
    }

    [Fact]
    public async Task ParseAsync_ArabicContent_ShouldReturnCorrectData()
    {
        var content = """[{"Name":"نابلس","Slug":"nablus","Governorate":"نابلس","Description":"مدينة فلسطينية"}]""";

        var result = await ParseJsonAsync<VillageImportRequest>(content);

        var row = Assert.Single(result);

        Assert.NotNull(row.Data);
        Assert.Null(row.Error);
        Assert.Equal("نابلس", row.Data.Name);
        Assert.Equal("نابلس", row.Data.Governorate);
        Assert.Equal("مدينة فلسطينية", row.Data.Description);
    }

    [Fact]
    public async Task ParseAsync_MultipleRecords_ShouldReturnCorrectRowNumbers()
    {
        var content = """[{"Name":"Nablus"},null,{"Name":"Jenin"}]""";

        var result = await ParseJsonAsync<VillageImportRequest>(content);

        Assert.Equal(3, result.Count);
        Assert.Equal(1, result[0].RowNumber);
        Assert.Equal(2, result[1].RowNumber);
        Assert.Equal(3, result[2].RowNumber);
        Assert.Equal("Record cannot be null.", result[1].Error);
    }

    [Fact]
    public async Task ParseAsync_UnknownProperties_ShouldIgnoreProperties()
    {
        var content = """[{"Name":"Nablus","Slug":"nablus","Governorate":"Nablus","UnknownProperty":"Unknown value"}]""";

        var result = await ParseJsonAsync<VillageImportRequest>(content);

        var row = Assert.Single(result);

        Assert.NotNull(row.Data);
        Assert.Null(row.Error);
        Assert.Equal("Nablus", row.Data.Name);
        Assert.Equal("nablus", row.Data.Slug);
        Assert.Equal("Nablus", row.Data.Governorate);
    }

    [Fact]
    public async Task ParseAsync_MaximumDepthExceeded_ShouldThrowJsonException()
    {
        var content = new string('[', 20) + "null" + new string(']', 20);

        await Assert.ThrowsAsync<JsonException>(() => ParseJsonAsync<VillageImportRequest>(content));
    }

    [Fact]
    public async Task ParseAsync_CancelledToken_ShouldThrowOperationCanceledException()
    {
        var content = """[{"Name":"Nablus","Slug":"nablus","Governorate":"Nablus"}]""";

        using var cancellationTokenSource = new CancellationTokenSource();

        cancellationTokenSource.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => ParseJsonAsync<VillageImportRequest>(content, cancellationTokenSource.Token));
    }

    [Fact]
    public async Task ParseAsync_CompletedParsing_ShouldLeaveStreamOpen()
    {
        var content = """[{"Name":"Nablus","Slug":"nablus","Governorate":"Nablus"}]""";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        var rows = new List<ImportRow<VillageImportRequest>>();

        await foreach (var row in _parser.ParseAsync<VillageImportRequest>(stream))
        {
            rows.Add(row);
        }

        Assert.Single(rows);
        Assert.True(stream.CanRead);
    }
}
