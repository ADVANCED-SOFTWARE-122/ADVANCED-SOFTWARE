
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Geography;
using Qaryati.Contracts.DTO.Requests.Geography;
using Qaryati.Contracts.DTO.Responses.Geography;

namespace Qaryati.Api.Controllers.Villages;

[ApiController]
[Route("api/v1/villages/geo-search")]
public sealed class VillageGeoSearchController(IGeoSearchService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(GeoSearchResultResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GeoSearchResultResponse>> Search([FromQuery] GeoSearchVillagesRequest request, CancellationToken cancellationToken)
    {
        return Ok(await service.SearchAsync(request, cancellationToken));
    }
}
