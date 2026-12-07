
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.PopulationDensity;
using Qaryati.Contracts.DTO.Requests.PopulationDensity;
using Qaryati.Contracts.DTO.Responses.PopulationDensity;

namespace Qaryati.Controllers.Population;

[ApiController]
[Route("api/v1/population/density")]
public sealed class PopulationDensityController(IPopulationDensityService service) : ControllerBase
{
    [HttpGet("villages/{villageId:int}")]
    [ProducesResponseType(typeof(VillageDensityResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VillageDensityResponse>> Get(int villageId,
    [FromQuery] VillageDensityRequest request, CancellationToken ct) =>
    Ok(await service.GetVillageAsync(villageId, request, ct));

    [HttpGet("compare")]
    [ProducesResponseType(typeof(DensityComparisonResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DensityComparisonResponse>> Compare(
    [FromQuery] CompareVillageDensityRequest request, CancellationToken ct) =>
    Ok(await service.CompareAsync(request, ct));
}
