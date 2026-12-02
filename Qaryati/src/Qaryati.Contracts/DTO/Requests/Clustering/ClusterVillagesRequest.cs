
namespace Qaryati.Contracts.DTO.Requests.Clustering;

public sealed class ClusterVillagesRequest
{
    public string Algorithm { get; set; } = "dbscan";
    public string? Governorate { get; set; }
    public double EpsilonKm { get; set; } = 10;
    public int MinPoints { get; set; } = 3;
    public int K { get; set; } = 3;
    public int MaxIterations { get; set; } = 100;
}
