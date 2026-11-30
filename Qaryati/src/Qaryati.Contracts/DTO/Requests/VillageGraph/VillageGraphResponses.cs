
namespace Qaryati.Contracts.DTO.Responses.VillageGraph;

public sealed record GraphNodeResponse(int Id, string Name, int Depth);
public sealed record GraphTraversalResponse(int VillageId, string Strategy, int MaxDepth, IReadOnlyList<GraphNodeResponse> Nodes);
public sealed record GraphPathResponse(int SourceVillageId, int TargetVillageId, bool Reachable, int HopCount, IReadOnlyList<GraphNodeResponse> Path);
public sealed record GraphComponentResponse(int ComponentId, int Size, IReadOnlyList<int> VillageIds);
public sealed record GraphComponentsResponse(string Mode, int ComponentCount, IReadOnlyList<GraphComponentResponse> Components);
public sealed record GraphCycleResponse(bool HasCycle, IReadOnlyList<int> CycleVillageIds);
