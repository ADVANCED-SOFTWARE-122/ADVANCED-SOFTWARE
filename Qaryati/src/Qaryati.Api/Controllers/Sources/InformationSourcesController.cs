
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.Sources;

namespace Qaryati.Api.Controllers.Sources;

[ApiController]
[Route("api/v1/[controller]")]
public class InformationSourcesController : ControllerBase
{
    private readonly IInformationSourceService _service;
    public InformationSourcesController(IInformationSourceService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var sources = await _service.GetAllAsync();
        return Ok(sources);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var source = await _service.GetByIdAsync(id);
        if (source is null) return NotFound();
        return Ok(source);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInformationSourceRequest request)
    {
        var source = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = source.Id }, source);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateInformationSourceRequest request)
    {
        var source = await _service.UpdateAsync(id, request);
        if (source is null) return NotFound();
        return Ok(source);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }
}
