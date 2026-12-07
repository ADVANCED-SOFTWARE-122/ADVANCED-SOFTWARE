
namespace Qaryati.Application.VillageGraph;

public sealed record GraphVillage(int Id, string Name);
public sealed record GraphRelationship(int SourceId, int TargetId, int Type);
public sealed record VillageGraphSnapshot(IReadOnlyList<GraphVillage> Villages, IReadOnlyList<GraphRelationship> Relationships);
