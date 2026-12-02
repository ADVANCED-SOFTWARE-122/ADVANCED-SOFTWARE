
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.PopulationForecasting;
using Qaryati.Contracts.DTO.Requests.PopulationForecasting;
using Qaryati.Contracts.DTO.Responses.PopulationForecasting;

namespace Qaryati.Controllers.Population;

[ApiController]
[Route("api/v1/population/forecast")]
public sealed class PopulationForecastController(IPopulationForecastService service) : ControllerBase
{
    [HttpGet("villages/{villageId:int}")]
    [ProducesResponseType(typeof(PopulationForecastResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PopulationForecastResponse>> Get(int villageId,
        [FromQuery] PopulationForecastRequest request, CancellationToken cancellationToken) =>
        Ok(await service.ForecastAsync(villageId, request, cancellationToken));
}
