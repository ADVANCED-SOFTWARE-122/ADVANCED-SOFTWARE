
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Contracts.DTO.Requests.VillageRelationships;
using Qaryati.Contracts.DTO.Responses.VillageRelationships;

namespace Qaryati.Controllers;

[ApiController]
[Route("api/v1/villages/{villageId:int}/relationships")]
public class VillageRelationshipsController : ControllerBase
{
    private readonly IVillageRelationshipService _service;

    public VillageRelationshipsController(IVillageRelationshipService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<VillageRelationshipResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<VillageRelationshipResponse>>> GetAll(int villageId)
    {
        return Ok(await _service.GetAllAsync(villageId));
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(VillageRelationshipResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VillageRelationshipResponse>> GetById(int villageId, int id)
    {
        return Ok(await _service.GetByIdAsync(villageId, id));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Editor")]
    [ProducesResponseType(typeof(VillageRelationshipResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<VillageRelationshipResponse>> Create(int villageId, [FromBody] CreateVillageRelationshipRequest request)
    {
        var result = await _service.CreateAsync(villageId, request);
        return CreatedAtAction(nameof(GetById), new { villageId, id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Editor")]
    [ProducesResponseType(typeof(VillageRelationshipResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<VillageRelationshipResponse>> Update(int villageId, int id, [FromBody] UpdateVillageRelationshipRequest request)
    {
        return Ok(await _service.UpdateAsync(villageId, id, request));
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
