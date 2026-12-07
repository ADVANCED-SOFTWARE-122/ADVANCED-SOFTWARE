
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.PopulationAnalytics;
using Qaryati.Contracts.DTO.Requests.PopulationAnalytics;
using Qaryati.Contracts.DTO.Responses.PopulationAnalytics;

namespace Qaryati.Controllers.Population;

[ApiController]
[Route("api/v1/population/analytics")]
public sealed class PopulationAnalyticsController(IPopulationAnalyticsService service) : ControllerBase
{
    [HttpGet("villages/{villageId:int}")]
    [ProducesResponseType(typeof(VillagePopulationAnalyticsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VillagePopulationAnalyticsResponse>> Analyze(int villageId,
    [FromQuery] PopulationAnalyticsRequest request, CancellationToken cancellationToken) =>
    Ok(await service.AnalyzeAsync(villageId, request, cancellationToken));

    [HttpGet("compare")]
    [ProducesResponseType(typeof(PopulationComparisonResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PopulationComparisonResponse>> Compare(
    [FromQuery] ComparePopulationGrowthRequest request, CancellationToken cancellationToken) =>
    Ok(await service.CompareAsync(request, cancellationToken));
}
