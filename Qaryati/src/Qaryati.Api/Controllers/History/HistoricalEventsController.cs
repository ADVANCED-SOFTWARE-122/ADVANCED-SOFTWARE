
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.History.Interfaces;
using Qaryati.Contracts.DTO.Requests.History;
using Qaryati.Contracts.DTO.Responses.History;
namespace Qaryati.Controllers.History;

[ApiController]
[Route("api/v1/villages/{villageId:int}/historical-events")]
public class HistoricalEventsController : ControllerBase
{
    private readonly IHistoricalEventService _service;
    public HistoricalEventsController(IHistoricalEventService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(
    typeof(List<HistoricalEventResponse>),
    StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<HistoricalEventResponse>>> GetAll(int villageId)
    {
        var events = await _service.GetByVillageAsync(villageId);
        return Ok(events);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(HistoricalEventResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HistoricalEventResponse>> GetById(int villageId, int id)
    {
        var result = await _service.GetByIdAsync(villageId, id);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Editor")]
    [ProducesResponseType(typeof(HistoricalEventResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HistoricalEventResponse>> Create(int villageId, [FromBody] CreateHistoricalEventRequest request)
    {
        var result = await _service.CreateAsync(villageId, request);

        return CreatedAtAction(nameof(GetById), new
        {
            villageId,
            id = result!.Id
        }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Editor")]
    [ProducesResponseType(typeof(HistoricalEventResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HistoricalEventResponse>> Update(int villageId, int id, [FromBody] UpdateHistoricalEventRequest request)
    {
        var result = await _service.UpdateAsync(villageId, id, request);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int villageId, int id)
    {
        await _service.DeleteAsync(villageId, id);
        return NoContent();
    }
}
