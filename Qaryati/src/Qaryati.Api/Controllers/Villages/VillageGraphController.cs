
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.VillageGraph;
using Qaryati.Contracts.DTO.Responses.VillageGraph;

namespace Qaryati.Controllers;

[ApiController]
[Route("api/v1/graph")]
public sealed class VillageGraphController(IVillageGraphService service) : ControllerBase
{
    [HttpGet("villages/{villageId:int}/traversal")]
    public async Task<ActionResult<GraphTraversalResponse>> Traverse(
        int villageId,
        [FromQuery] string strategy = "bfs",
        [FromQuery] int maxDepth = 3,
        CancellationToken cancellationToken = default) =>
        Ok(await service.TraverseAsync(
            villageId, strategy, maxDepth, cancellationToken));

    [HttpGet("villages/{sourceId:int}/shortest-path/{targetId:int}")]
    public async Task<ActionResult<GraphPathResponse>> ShortestPath(
        int sourceId, int targetId,
        CancellationToken cancellationToken) =>
        Ok(await service.ShortestPathAsync(
            sourceId, targetId, cancellationToken));

    [HttpGet("components")]
    public async Task<ActionResult<GraphComponentsResponse>> Components(
        [FromQuery] string mode = "weak",
        CancellationToken cancellationToken = default) =>
        Ok(await service.ComponentsAsync(mode, cancellationToken));

    [HttpGet("cycle")]
    public async Task<ActionResult<GraphCycleResponse>> Cycle(
        CancellationToken cancellationToken) =>
        Ok(await service.FindCycleAsync(cancellationToken));
}
