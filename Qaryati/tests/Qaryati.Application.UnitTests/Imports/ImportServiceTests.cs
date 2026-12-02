using System.Text.Json;
using Moq;
using Qaryati.Application.Imports;
using Qaryati.Application.Validation;
using Qaryati.Contracts.DTO.Requests.Imports;
using Qaryati.Contracts.Enums.Imports;
using Qaryati.Domain.Population;
using Qaryati.Domain.Villages;
using Xunit;

namespace Qaryati.Application.UnitTests.Imports;

public class ImportServiceTests
{
    private readonly Mock<IImportParser> _parserMock;
    private readonly Mock<IImportLookupRepository> _lookupRepositoryMock;
    private readonly Mock<IImportBatchRepository> _batchRepositoryMock;
    private readonly ImportService _service;

    public ImportServiceTests()
    {
        _parserMock = new Mock<IImportParser>();
        _lookupRepositoryMock = new Mock<IImportLookupRepository>();
        _batchRepositoryMock = new Mock<IImportBatchRepository>();

        _parserMock.SetupGet(x => x.Format).Returns(ImportFormat.Csv);

        _lookupRepositoryMock.Setup(x => x.GetExistingVillagesAsync(It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new Dictionary<string, int>());

        _lookupRepositoryMock.Setup(x => x.GetExistingPopulationRecordsAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new HashSet<(int, int)>());

        _lookupRepositoryMock.Setup(x => x.GetExistingSourceIdsAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new HashSet<int>());

        _batchRepositoryMock.Setup(x => x.InsertVillagesAsync(It.IsAny<IReadOnlyCollection<Village>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        _batchRepositoryMock.Setup(x => x.InsertPopulationRecordsAsync(It.IsAny<IReadOnlyCollection<PopulationRecord>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var villagePipeline = new ImportValidationPipeline<VillageImportRequest>(new VillageImportValidator());
        var populationPipeline = new ImportValidationPipeline<PopulationImportRequest>(new PopulationImportValidator());

        _service = new ImportService(new[] { _parserMock.Object }, _lookupRepositoryMock.Object, _batchRepositoryMock.Object, villagePipeline, populationPipeline);
    }

    private VillageImportRequest CreateVillage(string slug = "nablus")
    {
        return new VillageImportRequest
        {
            Name = "Nablus",
            Slug = slug,
            Governorate = "Nablus",
            Description = "Village description"
        };
    }

    private PopulationImportRequest CreatePopulation(int year = 2020, int? sourceId = null)
    {
        return new PopulationImportRequest
        {
            VillageSlug = "nablus",
            Population = 1000,
            ReferenceYear = year,
            SourceId = sourceId,
            Notes = "Population notes"
        };
    }

    private async IAsyncEnumerable<ImportRow<T>> CreateRows<T>(IEnumerable<T> records) where T : class
    {
        await Task.CompletedTask;

        int rowNumber = 1;

        foreach (var record in records)
        {
            yield return new ImportRow<T>(rowNumber++, record);
        }
    }

    private async IAsyncEnumerable<ImportRow<T>> CreateMalformedRows<T>(Exception exception) where T : class
    {
        await Task.CompletedTask;

        yield return new ImportRow<T>(1, null, "Invalid record.");

        throw exception;
    }

    private void SetupVillageRows(params VillageImportRequest[] records)
    {
        _parserMock.Setup(x => x.ParseAsync<VillageImportRequest>(It.IsAny<Stream>(), It.IsAny<CancellationToken>())).Returns(() => CreateRows(records));
    }

    private void SetupPopulationRows(params PopulationImportRequest[] records)
    {
        _parserMock.Setup(x => x.ParseAsync<PopulationImportRequest>(It.IsAny<Stream>(), It.IsAny<CancellationToken>())).Returns(() => CreateRows(records));
    }

    private void SetupExistingVillage()
    {
        _lookupRepositoryMock.Setup(x => x.GetExistingVillagesAsync(It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new Dictionary<string, int> { { "nablus", 1 } });
    }

    [Fact]
    public async Task ImportAsync_UnsupportedFormat_ShouldThrowArgumentException()
    {
        using var stream = new MemoryStream();

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.ImportAsync(stream, ImportType.Villages, (ImportFormat)99));

        Assert.Equal("Unsupported import format.", exception.Message);
    }

    [Fact]
    public async Task ImportAsync_UnsupportedType_ShouldThrowArgumentException()
    {
        using var stream = new MemoryStream();

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.ImportAsync(stream, (ImportType)99, ImportFormat.Csv));

        Assert.Equal("Unsupported import type.", exception.Message);
    }

    [Fact]
    public async Task ImportAsync_EmptyFile_ShouldReturnFailed()
    {
        SetupVillageRows();

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("Failed", result.Status);
        Assert.Equal(0, result.TotalRecords);
        Assert.Equal(0, result.ImportedRecords);
        Assert.Empty(result.Errors);

        _batchRepositoryMock.Verify(x => x.InsertVillagesAsync(It.IsAny<IReadOnlyCollection<Village>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ImportAsync_ValidVillage_ShouldReturnCompleted()
    {
        SetupVillageRows(CreateVillage());

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("Completed", result.Status);
        Assert.Equal(1, result.TotalRecords);
        Assert.Equal(1, result.ImportedRecords);
        Assert.Equal(0, result.InvalidRecords);
        Assert.Equal(0, result.DuplicateRecords);
        Assert.Equal(0, result.FailedRecords);
        Assert.Empty(result.Errors);

        _batchRepositoryMock.Verify(x => x.InsertVillagesAsync(It.IsAny<IReadOnlyCollection<Village>>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ImportAsync_MultipleValidVillages_ShouldImportAllRecords()
    {
        SetupVillageRows(CreateVillage("nablus"), CreateVillage("ramallah"), CreateVillage("jenin"));

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("Completed", result.Status);
        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(3, result.ImportedRecords);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task ImportAsync_InvalidVillage_ShouldReturnFailed()
    {
        var request = CreateVillage();
        request.Name = "";

        SetupVillageRows(request);

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("Failed", result.Status);
        Assert.Equal(1, result.TotalRecords);
        Assert.Equal(0, result.ImportedRecords);
        Assert.Equal(1, result.InvalidRecords);
        Assert.Contains(result.Errors, x => x.Row == 1 && x.Field == nameof(request.Name));

        _batchRepositoryMock.Verify(x => x.InsertVillagesAsync(It.IsAny<IReadOnlyCollection<Village>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ImportAsync_ValidAndInvalidVillages_ShouldReturnPartiallyCompleted()
    {
        var invalidVillage = CreateVillage("ramallah");
        invalidVillage.Name = "";

        SetupVillageRows(CreateVillage(), invalidVillage);

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("PartiallyCompleted", result.Status);
        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(1, result.ImportedRecords);
        Assert.Equal(1, result.InvalidRecords);
        Assert.Contains(result.Errors, x => x.Row == 2 && x.Field == nameof(invalidVillage.Name));
    }

    [Fact]
    public async Task ImportAsync_DuplicateVillageInFile_ShouldDetectDuplicate()
    {
        SetupVillageRows(CreateVillage(), CreateVillage());

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("PartiallyCompleted", result.Status);
        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(1, result.ImportedRecords);
        Assert.Equal(1, result.DuplicateRecords);
        Assert.Contains(result.Errors, x => x.Row == 2 && x.Field == "Slug" && x.Message == "Village already exists or is duplicated.");
    }

    [Fact]
    public async Task ImportAsync_ExistingVillageInDatabase_ShouldDetectDuplicate()
    {
        SetupExistingVillage();
        SetupVillageRows(CreateVillage());

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("Failed", result.Status);
        Assert.Equal(1, result.TotalRecords);
        Assert.Equal(0, result.ImportedRecords);
        Assert.Equal(1, result.DuplicateRecords);
        Assert.Contains(result.Errors, x => x.Field == "Slug");

        _batchRepositoryMock.Verify(x => x.InsertVillagesAsync(It.IsAny<IReadOnlyCollection<Village>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ImportAsync_ValidPopulationRecord_ShouldReturnCompleted()
    {
        SetupExistingVillage();
        SetupPopulationRows(CreatePopulation(2020, 1));

        _lookupRepositoryMock.Setup(x => x.GetExistingSourceIdsAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new HashSet<int> { 1 });

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.PopulationRecords, ImportFormat.Csv);

        Assert.Equal("Completed", result.Status);
        Assert.Equal(1, result.TotalRecords);
        Assert.Equal(1, result.ImportedRecords);
        Assert.Empty(result.Errors);

        _batchRepositoryMock.Verify(x => x.InsertPopulationRecordsAsync(It.IsAny<IReadOnlyCollection<PopulationRecord>>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ImportAsync_InvalidPopulationRecord_ShouldReturnFailed()
    {
        var request = CreatePopulation();
        request.Population = -100;

        SetupPopulationRows(request);

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.PopulationRecords, ImportFormat.Csv);

        Assert.Equal("Failed", result.Status);
        Assert.Equal(1, result.InvalidRecords);
        Assert.Equal(0, result.ImportedRecords);
        Assert.Contains(result.Errors, x => x.Field == nameof(request.Population));
    }

    [Fact]
    public async Task ImportAsync_VillageDoesNotExist_ShouldReturnInvalidRecord()
    {
        SetupPopulationRows(CreatePopulation());

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.PopulationRecords, ImportFormat.Csv);

        Assert.Equal("Failed", result.Status);
        Assert.Equal(1, result.InvalidRecords);
        Assert.Equal(0, result.ImportedRecords);
        Assert.Contains(result.Errors, x => x.Row == 1 && x.Field == "VillageSlug" && x.Message == "Village does not exist.");
    }

    [Fact]
    public async Task ImportAsync_SourceDoesNotExist_ShouldReturnInvalidRecord()
    {
        SetupExistingVillage();
        SetupPopulationRows(CreatePopulation(2020, 99));

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.PopulationRecords, ImportFormat.Csv);

        Assert.Equal("Failed", result.Status);
        Assert.Equal(1, result.InvalidRecords);
        Assert.Equal(0, result.ImportedRecords);
        Assert.Contains(result.Errors, x => x.Row == 1 && x.Field == "SourceId" && x.Message == "Information source does not exist.");
    }

    [Fact]
    public async Task ImportAsync_PopulationWithoutSource_ShouldReturnCompleted()
    {
        SetupExistingVillage();
        SetupPopulationRows(CreatePopulation());

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.PopulationRecords, ImportFormat.Csv);

        Assert.Equal("Completed", result.Status);
        Assert.Equal(1, result.ImportedRecords);
        Assert.Equal(0, result.InvalidRecords);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task ImportAsync_DuplicatePopulationInFile_ShouldDetectDuplicate()
    {
        SetupExistingVillage();
        SetupPopulationRows(CreatePopulation(), CreatePopulation());

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.PopulationRecords, ImportFormat.Csv);

        Assert.Equal("PartiallyCompleted", result.Status);
        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(1, result.ImportedRecords);
        Assert.Equal(1, result.DuplicateRecords);
        Assert.Contains(result.Errors, x => x.Row == 2 && x.Field == "ReferenceYear" && x.Message == "Population record already exists or is duplicated.");
    }

    [Fact]
    public async Task ImportAsync_ExistingPopulationInDatabase_ShouldDetectDuplicate()
    {
        SetupExistingVillage();
        SetupPopulationRows(CreatePopulation());

        _lookupRepositoryMock.Setup(x => x.GetExistingPopulationRecordsAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new HashSet<(int, int)> { (1, 2020) });

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.PopulationRecords, ImportFormat.Csv);

        Assert.Equal("Failed", result.Status);
        Assert.Equal(1, result.DuplicateRecords);
        Assert.Equal(0, result.ImportedRecords);
        Assert.Contains(result.Errors, x => x.Field == "ReferenceYear");

        _batchRepositoryMock.Verify(x => x.InsertPopulationRecordsAsync(It.IsAny<IReadOnlyCollection<PopulationRecord>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ImportAsync_DatabaseFailure_ShouldReportFailedRecords()
    {
        SetupVillageRows(CreateVillage("nablus"), CreateVillage("jenin"));

        _batchRepositoryMock.Setup(x => x.InsertVillagesAsync(It.IsAny<IReadOnlyCollection<Village>>(), It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("Database error"));

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("Failed", result.Status);
        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(0, result.ImportedRecords);
        Assert.Equal(2, result.FailedRecords);
        Assert.Equal(2, result.Errors.Count);
        Assert.All(result.Errors, x => Assert.Equal("Database", x.Field));
        Assert.All(result.Errors, x => Assert.Equal("Failed to save record batch.", x.Message));
    }

    [Fact]
    public async Task ImportAsync_MalformedJson_ShouldReturnStopped()
    {
        _parserMock.SetupGet(x => x.Format).Returns(ImportFormat.Json);

        _parserMock.Setup(x => x.ParseAsync<VillageImportRequest>(It.IsAny<Stream>(), It.IsAny<CancellationToken>())).Returns(() => CreateMalformedRows<VillageImportRequest>(new JsonException()));

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Json);

        Assert.Equal("Stopped", result.Status);
        Assert.Contains(result.Errors, x => x.Field == "File" && x.Message == "Malformed JSON file.");
    }

    [Fact]
    public async Task ImportAsync_MalformedImportFile_ShouldReturnStopped()
    {
        _parserMock.Setup(x => x.ParseAsync<VillageImportRequest>(It.IsAny<Stream>(), It.IsAny<CancellationToken>())).Returns(() => CreateMalformedRows<VillageImportRequest>(new ImportParsingException("Invalid file")));

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("Stopped", result.Status);
        Assert.Contains(result.Errors, x => x.Field == "File" && x.Message == "Malformed import file.");
    }

    [Fact]
    public async Task ImportAsync_Exactly500Records_ShouldInsertOneBatch()
    {
        var records = Enumerable.Range(1, 500).Select(x => CreateVillage($"village-{x}")).ToArray();

        SetupVillageRows(records);

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("Completed", result.Status);
        Assert.Equal(500, result.TotalRecords);
        Assert.Equal(500, result.ImportedRecords);

        _batchRepositoryMock.Verify(x => x.InsertVillagesAsync(It.Is<IReadOnlyCollection<Village>>(v => v.Count == 500), It.IsAny<CancellationToken>()), Times.Once);
        _batchRepositoryMock.Verify(x => x.InsertVillagesAsync(It.IsAny<IReadOnlyCollection<Village>>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ImportAsync_501Records_ShouldInsertTwoBatches()
    {
        var records = Enumerable.Range(1, 501).Select(x => CreateVillage($"village-{x}")).ToArray();

        SetupVillageRows(records);

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("Completed", result.Status);
        Assert.Equal(501, result.TotalRecords);
        Assert.Equal(501, result.ImportedRecords);

        _batchRepositoryMock.Verify(x => x.InsertVillagesAsync(It.Is<IReadOnlyCollection<Village>>(v => v.Count == 500), It.IsAny<CancellationToken>()), Times.Once);
        _batchRepositoryMock.Verify(x => x.InsertVillagesAsync(It.Is<IReadOnlyCollection<Village>>(v => v.Count == 1), It.IsAny<CancellationToken>()), Times.Once);
        _batchRepositoryMock.Verify(x => x.InsertVillagesAsync(It.IsAny<IReadOnlyCollection<Village>>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task ImportAsync_10000Records_ShouldReturnCompleted()
    {
        var records = Enumerable.Range(1, 10000).Select(x => CreateVillage($"village-{x}")).ToArray();

        SetupVillageRows(records);

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("Completed", result.Status);
        Assert.Equal(10000, result.TotalRecords);
        Assert.Equal(10000, result.ImportedRecords);
        Assert.Empty(result.Errors);

        _batchRepositoryMock.Verify(x => x.InsertVillagesAsync(It.IsAny<IReadOnlyCollection<Village>>(), It.IsAny<CancellationToken>()), Times.Exactly(20));
    }

    [Fact]
    public async Task ImportAsync_MoreThan10000Records_ShouldReturnStopped()
    {
        var records = Enumerable.Range(1, 10001).Select(x => CreateVillage($"village-{x}")).ToArray();

        SetupVillageRows(records);

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("Stopped", result.Status);
        Assert.Equal(10000, result.TotalRecords);
        Assert.Equal(10000, result.ImportedRecords);
        Assert.Contains(result.Errors, x => x.Row == 10001 && x.Field == "File" && x.Message == "Maximum 10000 records allowed.");

        _batchRepositoryMock.Verify(x => x.InsertVillagesAsync(It.IsAny<IReadOnlyCollection<Village>>(), It.IsAny<CancellationToken>()), Times.Exactly(20));
    }

    [Fact]
    public async Task ImportAsync_Cancellation_ShouldThrowOperationCanceledException()
    {
        SetupVillageRows(CreateVillage());

        _batchRepositoryMock.Setup(x => x.InsertVillagesAsync(It.IsAny<IReadOnlyCollection<Village>>(), It.IsAny<CancellationToken>())).ThrowsAsync(new OperationCanceledException());

        using var stream = new MemoryStream();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv));
    }

    [Fact]
    public async Task ImportAsync_SeparateImports_ShouldUseIndependentDuplicateDetection()
    {
        SetupVillageRows(CreateVillage());

        using var firstStream = new MemoryStream();
        using var secondStream = new MemoryStream();

        var firstResult = await _service.ImportAsync(firstStream, ImportType.Villages, ImportFormat.Csv);
        var secondResult = await _service.ImportAsync(secondStream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("Completed", firstResult.Status);
        Assert.Equal("Completed", secondResult.Status);
        Assert.Equal(1, firstResult.ImportedRecords);
        Assert.Equal(1, secondResult.ImportedRecords);
        Assert.Equal(0, secondResult.DuplicateRecords);
    }

    [Fact]
    public async Task ImportAsync_VillageMapping_ShouldStoreCorrectValues()
    {
        var request = CreateVillage();
        request.Name = " Nablus ";
        request.Governorate = " Nablus ";
        request.Description = " Village description ";

        SetupVillageRows(request);

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.Villages, ImportFormat.Csv);

        Assert.Equal("Completed", result.Status);

        _batchRepositoryMock.Verify(x => x.InsertVillagesAsync(It.Is<IReadOnlyCollection<Village>>(v => v.Count == 1 && v.First().Name == "Nablus" && v.First().Slug == "nablus" && v.First().Governorate == "Nablus" && v.First().Description == "Village description" && v.First().CreatedAtUtc != default && v.First().CreatedAtUtc == v.First().UpdatedAtUtc), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ImportAsync_PopulationMapping_ShouldStoreCorrectValues()
    {
        SetupExistingVillage();

        var request = CreatePopulation();
        request.Notes = " Population notes ";

        SetupPopulationRows(request);

        using var stream = new MemoryStream();

        var result = await _service.ImportAsync(stream, ImportType.PopulationRecords, ImportFormat.Csv);

        Assert.Equal("Completed", result.Status);

        _batchRepositoryMock.Verify(x => x.InsertPopulationRecordsAsync(It.Is<IReadOnlyCollection<PopulationRecord>>(r => r.Count == 1 && r.First().VillageId == 1 && r.First().Population == 1000 && r.First().ReferenceYear == 2020 && r.First().SourceId == null && r.First().Notes == "Population notes"), It.IsAny<CancellationToken>()), Times.Once);
    }
}
