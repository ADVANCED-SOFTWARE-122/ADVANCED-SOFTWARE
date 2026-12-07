using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Api.Helpers;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Responses.Jobs;

namespace Qaryati.Api.Controllers.Jobs;

[ApiController]
[Route("api/v1/jobs")]
[Authorize]
public class JobsController : ControllerBase
{
    private readonly IBackgroundJobService _jobService;

    public JobsController(IBackgroundJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet("{jobId:guid}")]
    [ProducesResponseType(typeof(JobStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<JobStatusResponse>> GetStatus(Guid jobId, CancellationToken cancellationToken)
    {
        if (!JobRequestHelper.TryGetOwnerId(User, out var ownerId))
            return Unauthorized();
        var result = await _jobService.GetStatusAsync(jobId, ownerId, cancellationToken);
        return Ok(result);
    }
}
