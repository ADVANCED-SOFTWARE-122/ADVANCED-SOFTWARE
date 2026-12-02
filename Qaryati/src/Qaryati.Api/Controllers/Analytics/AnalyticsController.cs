using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Responses.Analytics;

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
}
