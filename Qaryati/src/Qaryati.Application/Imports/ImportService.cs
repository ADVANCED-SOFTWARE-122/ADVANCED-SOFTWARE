using System.Text.Json;
using Qaryati.Contracts.Enums.Imports;
using Qaryati.Contracts.DTO.Requests.Imports;
using Qaryati.Contracts.DTO.Responses.Imports;
using Qaryati.Domain.Villages;
using Qaryati.Domain.Population;

namespace Qaryati.Application.Imports;

public class ImportService : IImportService
{
    private const int BatchSize = 500;
    private const int MaxRecords = 10000;

    private readonly IEnumerable<IImportParser> _parsers;
    private readonly IImportLookupRepository _lookupRepository;
    private readonly IImportBatchRepository _batchRepository;

    private readonly ImportValidationPipeline<VillageImportRequest>
        _villagePipeline;

    private readonly ImportValidationPipeline<PopulationImportRequest>
        _populationPipeline;

    public ImportService(
        IEnumerable<IImportParser> parsers,
        IImportLookupRepository lookupRepository,
        IImportBatchRepository batchRepository,
        ImportValidationPipeline<VillageImportRequest> villagePipeline,
        ImportValidationPipeline<PopulationImportRequest> populationPipeline)
    {
        _parsers = parsers;
        _lookupRepository = lookupRepository;
        _batchRepository = batchRepository;
        _villagePipeline = villagePipeline;
        _populationPipeline = populationPipeline;
    }

    public async Task<ImportResultResponse> ImportAsync(
        Stream stream,
        ImportType type,
        ImportFormat format,
        CancellationToken cancellationToken = default)
    {
        var parser = _parsers.FirstOrDefault(
            x => x.Format == format)
            ?? throw new ArgumentException("Unsupported import format.");

        var result = new ImportResultResponse();
        var detector = new ImportDuplicateDetector();

        switch (type)
        {
            case ImportType.Villages:

                await ProcessAsync(
                    parser.ParseAsync<VillageImportRequest>(
                        stream, cancellationToken),
                    _villagePipeline,
                    (batch, ct) => ProcessVillageBatchAsync(
                        batch, detector, result, ct),
                    result,
                    cancellationToken);

                break;

            case ImportType.PopulationRecords:

                await ProcessAsync(
                    parser.ParseAsync<PopulationImportRequest>(
                        stream, cancellationToken),
                    _populationPipeline,
                    (batch, ct) => ProcessPopulationBatchAsync(
                        batch, detector, result, ct),
                    result,
                    cancellationToken);

                break;

            default:
                throw new ArgumentException(
                    "Unsupported import type.");
        }

        if (result.Status == "Stopped")
            return result;

        result.Status =
            result.TotalRecords == 0 ||
            result.ImportedRecords == 0
                ? "Failed"
                : result.ImportedRecords == result.TotalRecords
                    ? "Completed"
                    : "PartiallyCompleted";

        return result;
    }

    private async Task ProcessAsync<T>(
        IAsyncEnumerable<ImportRow<T>> rows,
        ImportValidationPipeline<T> pipeline,
        Func<List<ImportRow<T>>, CancellationToken, Task> processBatch,
        ImportResultResponse result,
        CancellationToken cancellationToken)
        where T : class
    {
        var batch = new List<ImportRow<T>>(BatchSize);

        try
        {
            await foreach (var row in
                rows.WithCancellation(cancellationToken))
            {
                if (result.TotalRecords >= MaxRecords)
                {
                    AddError(
                        result,
                        row.RowNumber,
                        "File",
                        "Maximum 10000 records allowed.");

                    result.Status = "Stopped";
                    break;
                }

                result.TotalRecords++;

                var errors = await pipeline.ValidateAsync(
                    row, cancellationToken);

                if (errors.Count > 0)
                {
                    result.InvalidRecords++;
                    result.Errors.AddRange(errors);
                    continue;
                }

                batch.Add(row);

                if (batch.Count >= BatchSize)
                {
                    await processBatch(
                        batch, cancellationToken);

                    batch.Clear();
                }
            }
        }
        catch (JsonException)
        {
            result.Status = "Stopped";

            AddError(
                result,
                result.TotalRecords + 1,
                "File",
                "Malformed JSON file.");
        }
        catch (ImportParsingException)
        {
            result.Status = "Stopped";

            AddError(
                result,
                result.TotalRecords + 1,
                "File",
                "Malformed import file.");
        }

        if (batch.Count > 0)
        {
            await processBatch(batch, cancellationToken);
        }
    }

    private async Task ProcessVillageBatchAsync(
        List<ImportRow<VillageImportRequest>> batch,
        ImportDuplicateDetector detector,
        ImportResultResponse result,
        CancellationToken cancellationToken)
    {
        var slugs = batch
            .Select(x => x.Data!.Slug!)
            .Distinct()
            .ToArray();

        var existingVillages =
            await _lookupRepository.GetExistingVillagesAsync(
                slugs, cancellationToken);

        var villages = new List<Village>();
        var acceptedRows = new List<int>();

        foreach (var row in batch)
        {
            var data = row.Data!;

            if (existingVillages.ContainsKey(data.Slug!) ||
                detector.IsVillageDuplicate(data.Slug!))
            {
                result.DuplicateRecords++;

                AddError(
                    result,
                    row.RowNumber,
                    "Slug",
                    "Village already exists or is duplicated.");

                continue;
            }

            var now = DateTime.UtcNow;

            villages.Add(new Village
            {
                Name = data.Name!.Trim(),
                Slug = data.Slug!,
                Governorate = data.Governorate!.Trim(),
                Description = data.Description?.Trim(),
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            });

            acceptedRows.Add(row.RowNumber);
        }

        await SaveBatchAsync(
            villages,
            acceptedRows,
            _batchRepository.InsertVillagesAsync,
            result,
            cancellationToken);
    }

    private async Task ProcessPopulationBatchAsync(
        List<ImportRow<PopulationImportRequest>> batch,
        ImportDuplicateDetector detector,
        ImportResultResponse result,
        CancellationToken cancellationToken)
    {
        var slugs = batch
            .Select(x => x.Data!.VillageSlug!)
            .Distinct()
            .ToArray();

        var villages =
            await _lookupRepository.GetExistingVillagesAsync(
                slugs, cancellationToken);

        var villageIds = villages.Values
            .Distinct()
            .ToArray();

        var years = batch
            .Select(x => x.Data!.ReferenceYear!.Value)
            .Distinct()
            .ToArray();

        var sourceIds = batch
            .Where(x => x.Data!.SourceId.HasValue)
            .Select(x => x.Data!.SourceId!.Value)
            .Distinct()
            .ToArray();

        var existingRecords =
            await _lookupRepository
                .GetExistingPopulationRecordsAsync(
                    villageIds,
                    years,
                    cancellationToken);

        var existingSources =
            await _lookupRepository.GetExistingSourceIdsAsync(
                sourceIds, cancellationToken);

        var records = new List<PopulationRecord>();
        var acceptedRows = new List<int>();

        foreach (var row in batch)
        {
            var data = row.Data!;

            if (!villages.TryGetValue(
                data.VillageSlug!, out var villageId))
            {
                result.InvalidRecords++;

                AddError(
                    result,
                    row.RowNumber,
                    "VillageSlug",
                    "Village does not exist.");

                continue;
            }

            if (data.SourceId.HasValue &&
                !existingSources.Contains(data.SourceId.Value))
            {
                result.InvalidRecords++;

                AddError(
                    result,
                    row.RowNumber,
                    "SourceId",
                    "Information source does not exist.");

                continue;
            }

            var year = data.ReferenceYear!.Value;

            if (existingRecords.Contains((villageId, year)) ||
                detector.IsPopulationDuplicate(villageId, year))
            {
                result.DuplicateRecords++;

                AddError(
                    result,
                    row.RowNumber,
                    "ReferenceYear",
                    "Population record already exists or is duplicated.");

                continue;
            }

            records.Add(new PopulationRecord
            {
                VillageId = villageId,
                Population = data.Population!.Value,
                ReferenceYear = year,
                SourceId = data.SourceId,
                Notes = data.Notes?.Trim()
            });

            acceptedRows.Add(row.RowNumber);
        }

        await SaveBatchAsync(
            records,
            acceptedRows,
            _batchRepository.InsertPopulationRecordsAsync,
            result,
            cancellationToken);
    }

    private static async Task SaveBatchAsync<T>(
        List<T> records,
        List<int> rowNumbers,
        Func<IReadOnlyCollection<T>, CancellationToken, Task> save,
        ImportResultResponse result,
        CancellationToken cancellationToken)
    {
        if (records.Count == 0)
            return;

        try
        {
            await save(records, cancellationToken);

            result.ImportedRecords += records.Count;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception) when
            (!cancellationToken.IsCancellationRequested)
        {
            result.FailedRecords += records.Count;

            foreach (var rowNumber in rowNumbers)
            {
                AddError(
                    result,
                    rowNumber,
                    "Database",
                    "Failed to save record batch.");
            }
        }
    }

    private static void AddError(
        ImportResultResponse result,
        int row,
        string field,
        string message)
    {
        result.Errors.Add(new ImportErrorResponse
        {
            Row = row,
            Field = field,
            Message = message
        });
    }
}
