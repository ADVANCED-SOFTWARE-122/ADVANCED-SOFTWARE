
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Routes;
using Qaryati.Contracts.DTO.Requests.Routes;
using Qaryati.Contracts.DTO.Responses.Routes;

namespace Qaryati.Controllers.Routes;

[ApiController]
[Route("api/v1/routes")]
public sealed class RouteOptimizationController(
    IRouteOptimizationService service) : ControllerBase
{
    [HttpPost("optimize")]
    [ProducesResponseType(
        typeof(OptimizeVillageRouteResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<OptimizeVillageRouteResponse>> Optimize(
        [FromBody] OptimizeVillageRouteRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await service.OptimizeAsync(
            request,
            cancellationToken));
    }
}
