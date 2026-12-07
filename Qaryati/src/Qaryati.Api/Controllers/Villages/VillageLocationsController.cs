using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.Geography;

namespace Qaryati.Api.Controllers.Villages;

[ApiController]
[Route("api/v1/villages/{villageId:int}/locations")]
public class VillageLocationsController(IVillageLocationService service, IVillageLocationRouteService routeService, IValidator<CalculateVillageRouteRequest> routeValidator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(int villageId)
    {
        var locations = await service.GetAllAsync(villageId);
        if (locations is null) return NotFound(new { message = $"Village {villageId} was not found." });
        return Ok(locations);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int villageId, int id)
    {
        var location = await service.GetByIdAsync(villageId, id);
        if (location is null) return NotFound(new { message = "Village or location was not found." });
        return Ok(location);
    }

    [HttpGet("{locationId:int}/route")]
    public async Task<IActionResult> CalculateRoute(int villageId, int locationId, [FromQuery] CalculateVillageRouteRequest request)
    {
        await routeValidator.ValidateAndThrowAsync(request);
        var route = await routeService.CalculateAsync(villageId, locationId, request.OriginLatitude, request.OriginLongitude);
        if (route is null) return NotFound(new { message = "Village or location was not found." });
        return Ok(route);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int villageId, [FromBody] CreateVillageLocationRequest request)
    {
        var location = await service.CreateAsync(villageId, request);
        if (location is null) return NotFound(new { message = $"Village {villageId} was not found." });
        return CreatedAtAction(nameof(GetById), new { villageId, id = location.Id }, location);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int villageId, int id, [FromBody] UpdateVillageLocationRequest request)
    {
        var location = await service.UpdateAsync(villageId, id, request);
        if (location is null) return NotFound(new { message = "Village or location was not found." });
        return Ok(location);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int villageId, int id)
    {
        var deleted = await service.DeleteAsync(villageId, id);
        if (!deleted) return NotFound(new { message = "Village or location was not found." });
        return NoContent();
    }
}
