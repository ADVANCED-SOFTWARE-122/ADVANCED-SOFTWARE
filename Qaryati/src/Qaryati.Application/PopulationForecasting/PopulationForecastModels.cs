
namespace Qaryati.Application.PopulationForecasting;

public sealed record ForecastVillage(int Id, string Name);
public sealed record ForecastRecord(int Id, int VillageId, int Year, int Population);
public sealed record ForecastSnapshot(ForecastVillage? Village, IReadOnlyList<ForecastRecord> Records);
public sealed record ForecastPoint(int Year, double Population);
