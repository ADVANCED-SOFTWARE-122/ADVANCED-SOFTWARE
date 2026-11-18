
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Economy.Interfaces;
using Qaryati.Contracts.DTO.Requests.Economy;
using Qaryati.Contracts.DTO.Responses.Economy;

namespace Qaryati.Controllers;

[ApiController]
[Route("api/v1/villages/{villageId:int}/economic-activities")]
public class EconomicActivitiesController : ControllerBase
{
    private readonly IEconomicActivityService _service;

    public EconomicActivitiesController(IEconomicActivityService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(
        typeof(List<EconomicActivityResponse>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<EconomicActivityResponse>>> GetAll(
        int villageId)
    {
        var activities = await _service.GetByVillageAsync(villageId);
        return Ok(activities);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(
        typeof(EconomicActivityResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EconomicActivityResponse>> GetById(
        int villageId,
        int id)
    {
        var result = await _service.GetByIdAsync(villageId, id);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Editor")]
    [ProducesResponseType(
        typeof(EconomicActivityResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EconomicActivityResponse>> Create(
        int villageId,
        [FromBody] CreateEconomicActivityRequest request)
    {
        var result = await _service.CreateAsync(villageId, request);

        return CreatedAtAction(
            nameof(GetById),
            new { villageId, id = result.Id },
            result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Editor")]
    [ProducesResponseType(
        typeof(EconomicActivityResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EconomicActivityResponse>> Update(
        int villageId,
        int id,
        [FromBody] UpdateEconomicActivityRequest request)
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
