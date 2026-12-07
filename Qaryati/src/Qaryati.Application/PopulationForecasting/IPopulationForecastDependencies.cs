using Qaryati.Application.PopulationForecasting;

public interface IPopulationForecastStrategy
{
    string Key { get; }
    Func<int, double> Fit(IReadOnlyList<ForecastPoint> records);
}
