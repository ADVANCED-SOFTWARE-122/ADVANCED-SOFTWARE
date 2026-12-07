
namespace Qaryati.Contracts.DTO.Responses.Clustering;

public sealed record ClusterVillageResponse(int VillageId, string Name, string Governorate, double Latitude, double Longitude);
public sealed record GeographicClusterResponse(int ClusterId, int Size, double CentroidLatitude, double CentroidLongitude, IReadOnlyList<ClusterVillageResponse> Villages);
public sealed record ClusterVillagesResponse(string Algorithm, int TotalVillages, int ClusterCount, int NoiseCount, int Iterations, IReadOnlyList<GeographicClusterResponse> Clusters, IReadOnlyList<ClusterVillageResponse> Noise);
