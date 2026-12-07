using Qaryati.Contracts.DTO.Requests.PopulationForecasting;
using Qaryati.Contracts.DTO.Responses.PopulationForecasting;

public interface IPopulationForecastService
{
    Task<PopulationForecastResponse> ForecastAsync(int villageId, PopulationForecastRequest request, CancellationToken ct = default);
}
