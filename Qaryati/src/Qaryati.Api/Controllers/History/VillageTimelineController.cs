
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.HistoryTimeline;
using Qaryati.Contracts.DTO.Requests.History;
using Qaryati.Contracts.DTO.Responses.History;

namespace Qaryati.Controllers.History;

[ApiController]
[Route("api/v1/villages/{villageId:int}/timeline")]
public sealed class VillageTimelineController(IHistoryTimelineService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(VillageTimelineResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VillageTimelineResponse>> Get(int villageId,
    [FromQuery] VillageTimelineRequest request, CancellationToken ct) =>
    Ok(await service.GetAsync(villageId, request, ct));
}
