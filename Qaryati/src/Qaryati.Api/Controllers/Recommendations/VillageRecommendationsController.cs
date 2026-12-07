
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Recommendations;
using Qaryati.Contracts.DTO.Requests.Recommendations;
using Qaryati.Contracts.DTO.Responses.Recommendations;

namespace Qaryati.Controllers;

[ApiController]
[Route("api/v1/villages/{villageId:int}/recommendations")]
public sealed class VillageRecommendationsController(
IVillageRecommendationService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<VillageRecommendationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<VillageRecommendationResponse>>> Get(int villageId, [FromQuery] VillageRecommendationRequest request, CancellationToken cancellationToken)
    {
        return Ok(await service.RecommendAsync(villageId, request, cancellationToken));
    }
}
