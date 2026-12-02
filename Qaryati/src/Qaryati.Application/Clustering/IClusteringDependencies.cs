
using Qaryati.Contracts.DTO.Requests.Clustering;
using Qaryati.Contracts.DTO.Responses.Clustering;

namespace Qaryati.Application.Clustering;

public interface IClusterVillageRepository
{
    Task<IReadOnlyList<ClusterVillage>> GetVillagesAsync(string? governorate, CancellationToken ct);
}

public interface IGeographicClusteringStrategy
{
    string Key { get; }
    ClusterResult Cluster(IReadOnlyList<ClusterVillage> villages, ClusterVillagesRequest request, CancellationToken ct);
}

public interface IGeographicClusteringService
{
    Task<ClusterVillagesResponse> ClusterAsync(ClusterVillagesRequest request, CancellationToken ct = default);
}
