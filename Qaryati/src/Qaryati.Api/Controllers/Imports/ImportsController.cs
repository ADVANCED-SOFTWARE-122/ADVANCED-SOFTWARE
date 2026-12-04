
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Api.Helpers;
using Qaryati.Application.Imports;
using Qaryati.Application.Jobs;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.Enums.Imports;
using Qaryati.Domain.Enums;

namespace Qaryati.Api.Controllers.Imports;

[ApiController]
[Route("api/v1/imports")]
[Authorize(Roles = "Admin,Editor")]
public class ImportsController : ControllerBase
{
    private const long MaxFileSize = 20 * 1024 * 1024;

    private readonly IImportService _importService;

    public ImportsController(IImportService importService)
    {
        _importService = importService;
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxFileSize + 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxFileSize)]
    public async Task<IActionResult> Import(IFormFile file, [FromForm] ImportType type, CancellationToken cancellationToken)
    {
        var error = ValidateImport(file, type, out var format);

        if (error is not null)
            return BadRequest(new { message = error });

        await using var stream = file.OpenReadStream();

        var result = await _importService.ImportAsync(stream, type, format, cancellationToken);

        return Ok(result);
    }

    [HttpPost("jobs")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxFileSize + 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxFileSize)]
    public async Task<IActionResult> ImportInBackground(IFormFile file, [FromForm] ImportType type, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, [FromServices] IBackgroundJobService jobService, CancellationToken cancellationToken)
    {
        if (!JobRequestHelper.TryGetOwnerId(User, out var ownerId))
            return Unauthorized();

        if (!JobRequestHelper.IsValidIdempotencyKey(idempotencyKey))
            return BadRequest(new { message = "A valid Idempotency-Key header is required." });

        var error = ValidateImport(file, type, out var format);

        if (error is not null)
            return BadRequest(new { message = error });

        using var stream = new MemoryStream();

        await file.CopyToAsync(stream, cancellationToken);

        var payload = new BulkImportJobPayload
        {
            Type = type,
            Format = format
        };

        var request = new EnqueueJobRequest
        {
            Type = BackgroundJobType.BulkImport,
            OwnerId = ownerId,
            IdempotencyKey = idempotencyKey!.Trim(),
            Payload = JsonSerializer.Serialize(payload),
            FileContent = stream.ToArray()
        };

        var result = await jobService.EnqueueAsync(request, cancellationToken);

        return Accepted(result.StatusUrl, result);
    }

    private static string? ValidateImport(IFormFile file, ImportType type, out ImportFormat format)
    {
        format = default;

        if (file == null || file.Length == 0)
            return "File is required.";

        if (file.Length > MaxFileSize)
            return "Maximum file size is 20 MB.";

        if (!Enum.IsDefined(type))
            return "Invalid import type.";

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        switch (extension)
        {
            case ".csv":
                format = ImportFormat.Csv;
                break;

            case ".json":
                format = ImportFormat.Json;
                break;

            default:
                return "Only CSV and JSON files are supported.";
        }

        return null;
    }
}
