
namespace Qaryati.Application.Geography;

public interface IGeoSearchRepository
{
    Task<List<GeoSearchCandidate>> FindCandidatesAsync(double minLat, double maxLat, double minLon, double maxLon, bool crossesDateline, bool allLongitudes, double? minElevation, double? maxElevation, string? governorate, CancellationToken cancellationToken);
}
