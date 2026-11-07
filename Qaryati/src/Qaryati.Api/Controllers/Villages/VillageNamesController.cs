
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.VillageNames;
using Qaryati.Contracts.DTO.Responses.VillageNames;

namespace Qaryati.Api.Controllers.Villages;

[ApiController]
[Route("api/v1/villages/{villageId:int}/names")]
public class VillageNamesController(
    IVillageNameService villageNameService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<VillageNameResponse>>> GetAll(
        int villageId)
    {
        var names = await villageNameService.GetAllAsync(villageId);
        return Ok(names);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VillageNameResponse>> GetById(int villageId, int id)
    {
        var name = await villageNameService.GetByIdAsync(id);
        if (name is null || name.VillageId != villageId) return NotFound();
        return Ok(name);
    }

    [HttpPost]
    public async Task<ActionResult<VillageNameResponse>> Create(int villageId, [FromBody] CreateVillageNameRequest request)
    {
        var name = await villageNameService.CreateAsync(villageId, request);
        return CreatedAtAction(nameof(GetById), new { villageId, id = name.Id }, name);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<VillageNameResponse>> Update(int villageId, int id, [FromBody] UpdateVillageNameRequest request)
    {
        var existingName = await villageNameService.GetByIdAsync(id);
        if (existingName is null || existingName.VillageId != villageId) return NotFound();
        var updatedName = await villageNameService.UpdateAsync(id, request);
        if (updatedName is null) return NotFound();
        return Ok(updatedName);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int villageId, int id)
    {
        var existingName = await villageNameService.GetByIdAsync(id);
        if (existingName is null || existingName.VillageId != villageId) return NotFound();
        var deleted = await villageNameService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
