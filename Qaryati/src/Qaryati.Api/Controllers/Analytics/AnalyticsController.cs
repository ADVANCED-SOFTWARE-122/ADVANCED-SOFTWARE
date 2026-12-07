
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Api.Helpers;
using Qaryati.Application.Jobs;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Responses.Analytics;
using Qaryati.Domain.Enums;

namespace Qaryati.Controllers;

[ApiController]
[Route("api/v1/analytics")]
public class AnalyticsController : ControllerBase
{
    private readonly IGovernorateAnalyticsService _service;

    public AnalyticsController(IGovernorateAnalyticsService service)
    {
        _service = service;
    }

    [HttpGet("governorates/{id}/report")]
    public async Task<ActionResult<GovernorateReportResponse>> GetReport(string id, CancellationToken cancellationToken)
    {
        var report = await _service.GetReportAsync(id, cancellationToken);

        return Ok(report);
    }

    [Authorize]
    [HttpPost("governorates/{id}/report/jobs")]
    public async Task<IActionResult> CreateReportJob(string id, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, [FromServices] IBackgroundJobService jobService, CancellationToken cancellationToken)
    {
        if (!JobRequestHelper.TryGetOwnerId(User, out var ownerId))
            return Unauthorized();

        if (!JobRequestHelper.IsValidIdempotencyKey(idempotencyKey))
            return BadRequest(new { message = "A valid Idempotency-Key header is required." });

        if (string.IsNullOrWhiteSpace(id) || id.Trim().Length > 100)
            return BadRequest(new { message = "Invalid governorate." });

        var payload = new GovernorateAnalyticsJobPayload
        {
            Governorate = id.Trim()
        };

        var request = new EnqueueJobRequest
        {
            Type = BackgroundJobType.GovernorateAnalytics,
            OwnerId = ownerId,
            IdempotencyKey = idempotencyKey!.Trim(),
            Payload = JsonSerializer.Serialize(payload)
        };

        var result = await jobService.EnqueueAsync(request, cancellationToken);

        return Accepted(result.StatusUrl, result);
    }
}
