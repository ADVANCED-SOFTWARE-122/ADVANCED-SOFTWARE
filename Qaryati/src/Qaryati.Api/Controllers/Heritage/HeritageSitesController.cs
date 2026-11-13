
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Heritage.Interfaces;
using Qaryati.Contracts.DTO.Requests.Heritage;
using Qaryati.Contracts.DTO.Responses.Heritage;
namespace Qaryati.Controllers.Heritage;

[ApiController]
[Route("api/v1/villages/{villageId:int}/heritage-sites")]
public class HeritageSitesController : ControllerBase
{
    private readonly IHeritageSiteService _service;

    public HeritageSitesController(IHeritageSiteService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<HeritageSiteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<HeritageSiteResponse>>> GetAll(int villageId)
    {
        var sites = await _service.GetByVillageAsync(villageId);
        return Ok(sites);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(HeritageSiteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HeritageSiteResponse>> GetById(int villageId, int id)
    {
        var result = await _service.GetByIdAsync(villageId, id);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Editor")]
    [ProducesResponseType(typeof(HeritageSiteResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HeritageSiteResponse>> Create(int villageId, [FromBody] CreateHeritageSiteRequest request)
    {
        var result = await _service.CreateAsync(villageId, request);
        return CreatedAtAction(nameof(GetById), new { villageId, id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Editor")]
    [ProducesResponseType(typeof(HeritageSiteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HeritageSiteResponse>> Update(int villageId, int id, [FromBody] UpdateHeritageSiteRequest request)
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
