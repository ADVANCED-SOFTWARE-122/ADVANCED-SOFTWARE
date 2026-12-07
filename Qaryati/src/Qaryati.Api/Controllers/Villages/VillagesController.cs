
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.Villages;
using Microsoft.AspNetCore.Authorization;
namespace Qaryati.Api.Controllers.Villages;

[ApiController]
[Route("api/v1/[controller]")]
public class VillagesController : ControllerBase
{
    private readonly IVillageService _villageService;
    public VillagesController(IVillageService villageService)
    {
        _villageService = villageService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] VillageQueryRequest request)
    {
        var villages = await _villageService.GetAllAsync(request);
        return Ok(villages);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var village = await _villageService.GetByIdAsync(id);
        if (village == null)
        {
            return NotFound();
        }
        return Ok(village);
    }

    [Authorize(Roles = "Admin,Editor")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateVillageRequest request)
    {
        var village = await _villageService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = village.Id }, village);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _villageService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
