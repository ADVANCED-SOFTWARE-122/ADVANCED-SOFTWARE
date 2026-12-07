
namespace Qaryati.Contracts.DTO.Responses.GeoAnomalies;

public sealed record GeoAnomalyResponse(int VillageId, int? LocationId, string VillageName, string Governorate, string Type, string Severity, string Description, double? Latitude, double? Longitude, double? Measurement, int? RelatedVillageId);

public sealed record GeoAnomalyCountResponse(string Type, int Count);

public sealed record DetectGeoAnomaliesResponse(string Strategy, int TotalVillages, int TotalLocations, int AnomalyCount, IReadOnlyList<GeoAnomalyCountResponse> Counts, IReadOnlyList<GeoAnomalyResponse> Anomalies);
