
namespace Qaryati.Application.PopulationForecasting;

public sealed class ForecastVillageNotFoundException(int villageId) : Exception($"Village {villageId} was not found.");
public sealed class InsufficientForecastDataException(string message) : Exception(message);
