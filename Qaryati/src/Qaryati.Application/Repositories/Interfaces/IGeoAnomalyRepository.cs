using Qaryati.Application.GeoAnomalies;

public interface IGeoAnomalyRepository
{
    Task<IReadOnlyList<GeoObservation>> GetObservationsAsync(string? governorate, CancellationToken ct);
}
