using Qaryati.Application.PopulationForecasting;

public interface IPopulationForecastRepository
{
    Task<ForecastSnapshot> GetAsync(int villageId, CancellationToken ct);
}
