
using Qaryati.Contracts.DTO.Requests.GeoAnomalies;
using Qaryati.Contracts.DTO.Responses.GeoAnomalies;

namespace Qaryati.Application.GeoAnomalies;


public interface IGeoAnomalyStrategy
{
    string Key { get; }
    IReadOnlyList<GeoAnomalyFinding> Detect(IReadOnlyList<GeoObservation> observations, DetectGeoAnomaliesRequest request, CancellationToken ct);
}

