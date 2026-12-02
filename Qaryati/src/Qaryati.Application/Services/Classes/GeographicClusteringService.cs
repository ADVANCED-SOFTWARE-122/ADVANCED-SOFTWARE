
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.Clustering;
using Qaryati.Contracts.DTO.Responses.Clustering;

namespace Qaryati.Application.Clustering;

public sealed class GeographicClusteringService(
    IClusterVillageRepository repository,
    IEnumerable<IGeographicClusteringStrategy> strategies,
    IValidator<ClusterVillagesRequest> validator) : IGeographicClusteringService
{
    private readonly IReadOnlyDictionary<string, IGeographicClusteringStrategy> _strategies =
        strategies.ToDictionary(x => x.Key, StringComparer.OrdinalIgnoreCase);

    public async Task<ClusterVillagesResponse> ClusterAsync(ClusterVillagesRequest request, CancellationToken ct = default)
    {
        await validator.ValidateAndThrowAsync(request, ct);
        if (!_strategies.TryGetValue(request.Algorithm, out var strategy))
            throw new ValidationException("Unsupported clustering strategy.");

        var villages = (await repository.GetVillagesAsync(request.Governorate?.Trim(), ct))
            .OrderBy(x => x.Id).ToArray();

        if (villages.Length > 5000) throw new ValidationException("Clustering is limited to 5000 villages per request.");
        if (request.Algorithm == "kmeans" && request.K > villages.Length)
            throw new ValidationException("K cannot exceed the number of available villages.");
        if (villages.Length == 0) return new ClusterVillagesResponse(strategy.Key, 0, 0, 0, 0, [], []);

        var clustered = strategy.Cluster(villages, request, ct);

        ClusterVillageResponse Map(int index) => new(villages[index].Id, villages[index].Name,
            villages[index].Governorate, villages[index].Latitude, villages[index].Longitude);

        var groups = clustered.Groups.Select((group, index) =>
        {
            var indices = group.VillageIndices;
            var centroid = GeoMath.Centroid(indices.Select(i => (villages[i].Latitude, villages[i].Longitude)));

            return new GeographicClusterResponse(index + 1, indices.Length,
                Math.Round(centroid.Latitude, 6), Math.Round(centroid.Longitude, 6),
                indices.Select(Map).OrderBy(x => x.VillageId).ToArray());
        }).ToArray();

        var noise = clustered.NoiseIndices.Select(Map).OrderBy(x => x.VillageId).ToArray();
        return new ClusterVillagesResponse(strategy.Key, villages.Length, groups.Length, noise.Length, clustered.Iterations, groups, noise);
    }
}
