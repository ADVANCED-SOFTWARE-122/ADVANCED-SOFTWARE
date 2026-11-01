using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Responses.VillageImages;
namespace Qaryati.Api.Controllers.Villages;

[ApiController]
[Route("api/v1/villages/{villageId:int}/images")]
public class VillageImagesController(IVillageImageService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<VillageImageResponse>>> GetAll(int villageId)
    {
        return Ok(await service.GetAllAsync(villageId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VillageImageResponse>> GetById(int villageId, int id)
    {
        var image = await service.GetByIdAsync(villageId, id);
        if (image is null) return NotFound();
        return Ok(image);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<VillageImageResponse>> Upload(int villageId, IFormFile file, [FromForm] string title, [FromForm] string? description)
    {
        try
        {
            var image = await service.UploadAsync(
                villageId, file, title, description);

            if (image is null)
                return NotFound(new { message = "Village not found." });

            return CreatedAtAction(
                nameof(GetById),
                new { villageId, id = image.Id },
                image);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}/file")]
    public async Task<IActionResult> GetFile(
        int villageId, int id)
    {
        var result = await service.GetFileAsync(villageId, id);
        if (result is null) return NotFound();
        return File(result.Value.File, result.Value.ContentType);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int villageId, int id)
    {
        var deleted = await service.DeleteAsync(villageId, id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
