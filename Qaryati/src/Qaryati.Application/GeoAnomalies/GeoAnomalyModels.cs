
namespace Qaryati.Application.GeoAnomalies;

public sealed record GeoObservation(int VillageId, int? LocationId, string VillageName, string Governorate, double? Latitude, double? Longitude);

public sealed record GeoAnomalyFinding(GeoObservation Observation, string Type, string Severity, string Description, double? Measurement = null, int? RelatedVillageId = null);
