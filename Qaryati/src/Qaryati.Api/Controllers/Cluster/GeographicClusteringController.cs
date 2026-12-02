
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Clustering;
using Qaryati.Contracts.DTO.Requests.Clustering;
using Qaryati.Contracts.DTO.Responses.Clustering;

namespace Qaryati.Controllers;

[ApiController]
[Route("api/v1/analytics/geographic-clusters")]
public sealed class GeographicClusteringController(IGeographicClusteringService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ClusterVillagesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClusterVillagesResponse>> Get(
        [FromQuery] ClusterVillagesRequest request, CancellationToken cancellationToken)
    {
        return Ok(await service.ClusterAsync(request, cancellationToken));
    }
}
