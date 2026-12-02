using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Imports;
using Qaryati.Contracts.Enums.Imports;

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
    public async Task<IActionResult> Import(
        IFormFile file,
        [FromForm] ImportType type,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new
            {
                message = "File is required."
            });
        }

        if (file.Length > MaxFileSize)
        {
            return BadRequest(new
            {
                message = "Maximum file size is 20 MB."
            });
        }

        if (!Enum.IsDefined(type))
        {
            return BadRequest(new
            {
                message = "Invalid import type."
            });
        }

        var extension = Path.GetExtension(file.FileName)
            .ToLowerInvariant();

        ImportFormat format;

        switch (extension)
        {
            case ".csv":
                format = ImportFormat.Csv;
                break;

            case ".json":
                format = ImportFormat.Json;
                break;

            default:
                return BadRequest(new
                {
                    message = "Only CSV and JSON files are supported."
                });
        }

        await using var stream = file.OpenReadStream();

        var result = await _importService.ImportAsync(
            stream,
            type,
            format,
            cancellationToken);

        return Ok(result);
    }
}
