
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Facilities.Interfaces;
using Qaryati.Contracts.DTO.Requests.Facilities;
using Qaryati.Contracts.DTO.Responses.Facilities;

namespace Qaryati.Controllers;

[ApiController]
[Route("api/v1/villages/{villageId:int}/facilities")]
public class PublicFacilitiesController : ControllerBase
{
    private readonly IPublicFacilityService _service;

    public PublicFacilitiesController(IPublicFacilityService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(
        typeof(List<PublicFacilityResponse>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<PublicFacilityResponse>>> GetAll(
        int villageId)
    {
        var facilities = await _service.GetByVillageAsync(villageId);
        return Ok(facilities);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(
        typeof(PublicFacilityResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicFacilityResponse>> GetById(
        int villageId,
        int id)
    {
        var result = await _service.GetByIdAsync(villageId, id);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Editor")]
    [ProducesResponseType(
        typeof(PublicFacilityResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicFacilityResponse>> Create(
        int villageId,
        [FromBody] CreatePublicFacilityRequest request)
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
        typeof(PublicFacilityResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicFacilityResponse>> Update(
        int villageId,
        int id,
        [FromBody] UpdatePublicFacilityRequest request)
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
