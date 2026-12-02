using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Responses.Heritage;

namespace Qaryati.Controllers;

[ApiController]
[Route("api/v1/heritage")]
public class HeritagePriorityController : ControllerBase
{
    private readonly IHeritagePriorityService _service;

    public HeritagePriorityController(IHeritagePriorityService service)
    {
        _service = service;
    }

    [HttpGet("preservation-priorities")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(HeritagePriorityReportResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<HeritagePriorityReportResponse>> GetPriorities(CancellationToken cancellationToken)
    {
        var result = await _service.GetPrioritiesAsync(cancellationToken);
        return Ok(result);
    }
}
