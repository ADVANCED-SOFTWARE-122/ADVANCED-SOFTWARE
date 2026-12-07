
namespace Qaryati.Application.Clustering;

public sealed record ClusterVillage(int Id, string Name, string Governorate, double Latitude, double Longitude);
public sealed record ClusterGroup(int[] VillageIndices);
public sealed record ClusterResult(IReadOnlyList<ClusterGroup> Groups, int[] NoiseIndices, int Iterations);
