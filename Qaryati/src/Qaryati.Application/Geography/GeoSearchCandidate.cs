
namespace Qaryati.Application.Geography;

public sealed record GeoSearchCandidate(int VillageId, string Name, string Governorate, double Latitude, double Longitude, double? Elevation);
