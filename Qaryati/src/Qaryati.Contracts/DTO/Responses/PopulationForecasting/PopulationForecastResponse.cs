
namespace Qaryati.Contracts.DTO.Responses.PopulationForecasting;

public sealed record ForecastHistoryPoint(int Year, int Population);
public sealed record ForecastPredictionPoint(int Year, long Population);
public sealed record ForecastAccuracyResponse(int TestCount, double? Mae, double? Rmse, double? MapePercent);

public sealed record PopulationForecastResponse(int VillageId, string VillageName, string Strategy, int FirstYear, int LastYear, int RecordCount, IReadOnlyList<ForecastHistoryPoint> History, IReadOnlyList<ForecastPredictionPoint> Forecast, ForecastAccuracyResponse Accuracy);
