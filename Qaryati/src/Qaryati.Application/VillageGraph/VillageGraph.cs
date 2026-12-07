
namespace Qaryati.Application.VillageGraph;

public sealed class VillageGraph
{
    public IReadOnlyDictionary<int, string> Names { get; }
    public IReadOnlyDictionary<int, int[]> Outgoing { get; }
    public IReadOnlyDictionary<int, int[]> Incoming { get; }

    public VillageGraph(VillageGraphSnapshot snapshot)
    {
        var names = snapshot.Villages.ToDictionary(x => x.Id, x => x.Name);
        var outgoing = names.Keys.ToDictionary(id => id, _ => new SortedSet<int>());
        var incoming = names.Keys.ToDictionary(id => id, _ => new SortedSet<int>());

        foreach (var edge in snapshot.Relationships)
        {
            if (!names.ContainsKey(edge.SourceId) || !names.ContainsKey(edge.TargetId)) continue;
            outgoing[edge.SourceId].Add(edge.TargetId);
            incoming[edge.TargetId].Add(edge.SourceId);
        }

        Names = names;
        Outgoing = outgoing.ToDictionary(x => x.Key, x => x.Value.ToArray());
        Incoming = incoming.ToDictionary(x => x.Key, x => x.Value.ToArray());
    }

    public void RequireVillage(int id)
    {
        if (!Names.ContainsKey(id)) throw new GraphVillageNotFoundException(id);
    }
}
