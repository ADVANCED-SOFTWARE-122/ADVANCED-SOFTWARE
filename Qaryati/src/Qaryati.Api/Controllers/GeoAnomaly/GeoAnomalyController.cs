
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.GeoAnomalies;
using Qaryati.Contracts.DTO.Requests.GeoAnomalies;
using Qaryati.Contracts.DTO.Responses.GeoAnomalies;

namespace Qaryati.Controllers;

[ApiController]
[Route("api/v1/analytics/geographic-anomalies")]
public sealed class GeoAnomalyController(IGeoAnomalyService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(DetectGeoAnomaliesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DetectGeoAnomaliesResponse>> Get([FromQuery] DetectGeoAnomaliesRequest request, CancellationToken cancellationToken)
    {
        return Ok(await service.DetectAsync(request, cancellationToken));
    }
}
