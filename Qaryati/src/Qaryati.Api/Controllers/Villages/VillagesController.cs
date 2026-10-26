using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Services.Interfaces;

namespace Qaryati.Api.Controllers.Villages;

[ApiController]
[Route("api/[controller]")]
public class VillagesController : ControllerBase
{
    private readonly IVillageService _villageService;

    public VillagesController(IVillageService villageService)
    {
        _villageService = villageService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var villages = await _villageService.GetAllAsync();
        return Ok(villages);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var village = await _villageService.GetByIdAsync(id);

        if (village == null)
            return NotFound();

        return Ok(village);
    }
}