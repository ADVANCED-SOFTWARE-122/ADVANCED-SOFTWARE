using System.Text.Json;
using Qaryati.Application.Imports;
using Qaryati.Domain.Enums;
using Qaryati.Domain.Jobs;

namespace Qaryati.Application.Jobs;

public class BulkImportJobHandler : IBackgroundJobHandler
{
    private readonly IBackgroundImportService _importService;

    public BulkImportJobHandler(IBackgroundImportService importService)
    {
        _importService = importService;
    }

    public BackgroundJobType Type => BackgroundJobType.BulkImport;

    public async Task<string> ExecuteAsync(BackgroundJob job, IJobProgressReporter progressReporter, CancellationToken cancellationToken = default)
    {
        BulkImportJobPayload? payload;
        try
        {
            payload = JsonSerializer.Deserialize<BulkImportJobPayload>(job.Payload);
        }
        catch (JsonException exception)
        {
            throw new PermanentJobException("Invalid bulk import payload.", exception);
        }

        if (payload is null || !Enum.IsDefined(payload.Type) || !Enum.IsDefined(payload.Format))
            throw new PermanentJobException("Invalid bulk import parameters.");

        if (job.FileContent is null || job.FileContent.Length == 0)
            throw new PermanentJobException("The import file is missing.");
        await progressReporter.ReportAsync(10, cancellationToken);

        using var stream = new MemoryStream(job.FileContent, writable: false);
        var result = await _importService.ImportInBackgroundAsync(stream, payload.Type, payload.Format, progressReporter, cancellationToken);
        await progressReporter.ReportAsync(95, cancellationToken);
        var serializedResult = JsonSerializer.Serialize(result);
        await progressReporter.ReportAsync(99, cancellationToken);

        return serializedResult;
    }
}
