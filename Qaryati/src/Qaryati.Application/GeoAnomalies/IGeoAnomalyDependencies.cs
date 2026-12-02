
using Qaryati.Contracts.DTO.Requests.GeoAnomalies;
using Qaryati.Contracts.DTO.Responses.GeoAnomalies;

namespace Qaryati.Application.GeoAnomalies;

public interface IGeoAnomalyRepository
{
    Task<IReadOnlyList<GeoObservation>> GetObservationsAsync(string? governorate, CancellationToken ct);
}

public interface IGeoAnomalyStrategy
{
    string Key { get; }
    IReadOnlyList<GeoAnomalyFinding> Detect(IReadOnlyList<GeoObservation> observations,DetectGeoAnomaliesRequest request, CancellationToken ct);
}

public interface IGeoAnomalyService
{
    Task<DetectGeoAnomaliesResponse> DetectAsync(DetectGeoAnomaliesRequest request, CancellationToken ct = default);
}
