using Qaryati.Contracts.DTO.Requests.GeoAnomalies;
using Qaryati.Contracts.DTO.Responses.GeoAnomalies;

public interface IGeoAnomalyService
{
    Task<DetectGeoAnomaliesResponse> DetectAsync(DetectGeoAnomaliesRequest request, CancellationToken ct = default);
}
