using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Population.Interfaces;
using Qaryati.Contracts.DTO.Requests.Population;

namespace Qaryati.Api.Controllers.Population;

[ApiController]
[Route("api/v1/villages/{villageId:int}/population-records")]
public class PopulationRecordsController : ControllerBase
{
    private readonly IPopulationRecordService _populationRecordService;

    public PopulationRecordsController(
        IPopulationRecordService populationRecordService)
    {
        _populationRecordService = populationRecordService;
    }

    [HttpGet]
    public async Task<IActionResult> GetByVillage(int villageId)
    {
        var records = await _populationRecordService.GetByVillageAsync(villageId);
        if (records is null) return NotFound();
        return Ok(records);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int villageId, int id)
    {
        var record = await _populationRecordService.GetByIdAsync(villageId, id);
        if (record is null) return NotFound();
        return Ok(record);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int villageId, CreatePopulationRecordRequest request)
    {
        try
        {
            var record = await _populationRecordService.CreateAsync(villageId, request);
            if (record is null) return NotFound();

            return CreatedAtAction(nameof(GetById), new { villageId, id = record.Id }, record);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int villageId, int id, UpdatePopulationRecordRequest request)
    {
        try
        {
            var record = await _populationRecordService.UpdateAsync(villageId, id, request);
            if (record is null) return NotFound();
            return Ok(record);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int villageId, int id)
    {
        var deleted = await _populationRecordService.DeleteAsync(villageId, id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
