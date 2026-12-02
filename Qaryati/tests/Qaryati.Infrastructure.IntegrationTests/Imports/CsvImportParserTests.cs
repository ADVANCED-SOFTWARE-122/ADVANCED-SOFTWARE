using System.Text;
using Qaryati.Application.Imports;
using Qaryati.Contracts.DTO.Requests.Imports;
using Qaryati.Contracts.Enums.Imports;
using Qaryati.Infrastructure.Imports;
using Xunit;

namespace Qaryati.Infrastructure.IntegrationTests.Imports;

public class CsvImportParserTests
{
    private readonly CsvImportParser _parser;

    public CsvImportParserTests()
    {
        _parser = new CsvImportParser();
    }

    private async Task<List<ImportRow<T>>> ParseCsvAsync<T>(string content, CancellationToken cancellationToken = default) where T : class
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
    public void Format_ShouldReturnCsv()
    {
        Assert.Equal(ImportFormat.Csv, _parser.Format);
    }

    [Fact]
    public async Task ParseAsync_ValidVillage_ShouldReturnCorrectData()
    {
        var content = "Name,Slug,Governorate,Description\nNablus,nablus,Nablus,Village description";

        var result = await ParseCsvAsync<VillageImportRequest>(content);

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
        var content = "Name,Slug,Governorate,Description\nNablus,nablus,Nablus,Description 1\nJenin,jenin,Jenin,Description 2\nRamallah,ramallah,Ramallah,Description 3";

        var result = await ParseCsvAsync<VillageImportRequest>(content);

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
        var content = "VillageSlug,Population,ReferenceYear,SourceId,Notes\nnablus,1000,2020,1,Population notes";

        var result = await ParseCsvAsync<PopulationImportRequest>(content);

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
    public async Task ParseAsync_EmptyFile_ShouldReturnNoRecords()
    {
        var result = await ParseCsvAsync<VillageImportRequest>("");

        Assert.Empty(result);
    }

    [Fact]
    public async Task ParseAsync_HeaderOnly_ShouldReturnNoRecords()
    {
        var content = "Name,Slug,Governorate,Description\n";

        var result = await ParseCsvAsync<VillageImportRequest>(content);

        Assert.Empty(result);
    }

    [Fact]
    public async Task ParseAsync_UppercaseHeaders_ShouldReturnCorrectData()
    {
        var content = "NAME,SLUG,GOVERNORATE,DESCRIPTION\nNablus,nablus,Nablus,Description";

        var result = await ParseCsvAsync<VillageImportRequest>(content);

        var row = Assert.Single(result);

        Assert.NotNull(row.Data);
        Assert.Null(row.Error);
        Assert.Equal("Nablus", row.Data.Name);
        Assert.Equal("nablus", row.Data.Slug);
    }

    [Fact]
    public async Task ParseAsync_HeadersWithSpaces_ShouldReturnCorrectData()
    {
        var content = " Name , Slug , Governorate , Description \nNablus,nablus,Nablus,Description";

        var result = await ParseCsvAsync<VillageImportRequest>(content);

        var row = Assert.Single(result);

        Assert.NotNull(row.Data);
        Assert.Null(row.Error);
        Assert.Equal("nablus", row.Data.Slug);
    }

    [Fact]
    public async Task ParseAsync_ValuesWithSpaces_ShouldTrimValues()
    {
        var content = "Name,Slug,Governorate,Description\n Nablus , nablus , Nablus , Description ";

        var result = await ParseCsvAsync<VillageImportRequest>(content);

        var row = Assert.Single(result);

        Assert.NotNull(row.Data);
        Assert.Null(row.Error);
        Assert.Equal("Nablus", row.Data.Name);
        Assert.Equal("nablus", row.Data.Slug);
        Assert.Equal("Nablus", row.Data.Governorate);
        Assert.Equal("Description", row.Data.Description);
    }

    [Fact]
    public async Task ParseAsync_BlankLines_ShouldIgnoreEmptyLines()
    {
        var content = "Name,Slug,Governorate,Description\n\nNablus,nablus,Nablus,Description\n\nJenin,jenin,Jenin,Description\n\n";

        var result = await ParseCsvAsync<VillageImportRequest>(content);

        Assert.Equal(2, result.Count);
        Assert.All(result, x => Assert.Null(x.Error));
    }

    [Fact]
    public async Task ParseAsync_InvalidPopulationValue_ShouldReturnError()
    {
        var content = "VillageSlug,Population,ReferenceYear,SourceId,Notes\nnablus,abc,2020,1,Notes";

        var result = await ParseCsvAsync<PopulationImportRequest>(content);

        var row = Assert.Single(result);

        Assert.Null(row.Data);
        Assert.Equal("Invalid CSV record.", row.Error);
    }

    [Fact]
    public async Task ParseAsync_InvalidReferenceYearType_ShouldReturnError()
    {
        var content = "VillageSlug,Population,ReferenceYear,SourceId,Notes\nnablus,1000,abc,1,Notes";

        var result = await ParseCsvAsync<PopulationImportRequest>(content);

        var row = Assert.Single(result);

        Assert.Null(row.Data);
        Assert.Equal("Invalid CSV record.", row.Error);
    }

    [Fact]
    public async Task ParseAsync_InvalidSourceIdType_ShouldReturnError()
    {
        var content = "VillageSlug,Population,ReferenceYear,SourceId,Notes\nnablus,1000,2020,abc,Notes";

        var result = await ParseCsvAsync<PopulationImportRequest>(content);

        var row = Assert.Single(result);

        Assert.Null(row.Data);
        Assert.Equal("Invalid CSV record.", row.Error);
    }

    [Fact]
    public async Task ParseAsync_MissingRequiredHeader_ShouldReturnError()
    {
        var content = "Name,Governorate,Description\nNablus,Nablus,Description";

        var result = await ParseCsvAsync<VillageImportRequest>(content);

        var row = Assert.Single(result);

        Assert.Null(row.Data);
        Assert.Equal("Invalid CSV record.", row.Error);
    }

    [Fact]
    public async Task ParseAsync_InvalidAndValidRecords_ShouldContinueParsing()
    {
        var content = "VillageSlug,Population,ReferenceYear,SourceId,Notes\nnablus,abc,2020,1,Invalid\njenin,2000,2021,1,Valid";

        var result = await ParseCsvAsync<PopulationImportRequest>(content);

        Assert.Equal(2, result.Count);
        Assert.Null(result[0].Data);
        Assert.Equal("Invalid CSV record.", result[0].Error);
        Assert.NotNull(result[1].Data);
        Assert.Null(result[1].Error);
        Assert.Equal("jenin", result[1].Data!.VillageSlug);
        Assert.Equal(2000, result[1].Data!.Population);
    }

    [Fact]
    public async Task ParseAsync_OptionalEmptyValues_ShouldParseSuccessfully()
    {
        var content = "VillageSlug,Population,ReferenceYear,SourceId,Notes\nnablus,1000,2020,,";

        var result = await ParseCsvAsync<PopulationImportRequest>(content);

        var row = Assert.Single(result);

        Assert.NotNull(row.Data);
        Assert.Null(row.Error);
        Assert.Null(row.Data.SourceId);
        Assert.True(string.IsNullOrEmpty(row.Data.Notes));
    }

    [Fact]
    public async Task ParseAsync_ArabicContent_ShouldReturnCorrectData()
    {
        var content = "Name,Slug,Governorate,Description\nنابلس,nablus,نابلس,مدينة فلسطينية";

        var result = await ParseCsvAsync<VillageImportRequest>(content);

        var row = Assert.Single(result);

        Assert.NotNull(row.Data);
        Assert.Null(row.Error);
        Assert.Equal("نابلس", row.Data.Name);
        Assert.Equal("نابلس", row.Data.Governorate);
        Assert.Equal("مدينة فلسطينية", row.Data.Description);
    }

    [Fact]
    public async Task ParseAsync_QuotedValueWithComma_ShouldReturnCorrectData()
    {
        var content = "Name,Slug,Governorate,Description\nNablus,nablus,Nablus,\"Historical, cultural village\"";

        var result = await ParseCsvAsync<VillageImportRequest>(content);

        var row = Assert.Single(result);

        Assert.NotNull(row.Data);
        Assert.Null(row.Error);
        Assert.Equal("Historical, cultural village", row.Data.Description);
    }

    [Fact]
    public async Task ParseAsync_MultipleRecords_ShouldReturnCorrectRowNumbers()
    {
        var content = "Name,Slug,Governorate,Description\nNablus,nablus,Nablus,Description\nJenin,jenin,Jenin,Description\nRamallah,ramallah,Ramallah,Description";

        var result = await ParseCsvAsync<VillageImportRequest>(content);

        Assert.Equal(3, result.Count);
        Assert.Equal(1, result[0].RowNumber);
        Assert.Equal(2, result[1].RowNumber);
        Assert.Equal(3, result[2].RowNumber);
    }

    [Fact]
    public async Task ParseAsync_CancelledToken_ShouldThrowOperationCanceledException()
    {
        var content = "Name,Slug,Governorate,Description\nNablus,nablus,Nablus,Description";

        using var cancellationTokenSource = new CancellationTokenSource();

        cancellationTokenSource.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => ParseCsvAsync<VillageImportRequest>(content, cancellationTokenSource.Token));
    }

    [Fact]
    public async Task ParseAsync_CompletedParsing_ShouldLeaveStreamOpen()
    {
        var content = "Name,Slug,Governorate,Description\nNablus,nablus,Nablus,Description";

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
