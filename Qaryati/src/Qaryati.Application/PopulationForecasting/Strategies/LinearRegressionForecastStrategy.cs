
namespace Qaryati.Application.PopulationForecasting.Strategies;

public sealed class LinearRegressionForecastStrategy : IPopulationForecastStrategy
{
    public string Key => "linear";

    public Func<int, double> Fit(IReadOnlyList<ForecastPoint> records)
    {
        if (records.Count < 2) throw new InsufficientForecastDataException("Linear regression requires at least two distinct years.");

        var meanYear = records.Average(x => (double)x.Year);
        var meanPopulation = records.Average(x => x.Population);
        var numerator = records.Sum(x => (x.Year - meanYear) * (x.Population - meanPopulation));
        var denominator = records.Sum(x => Math.Pow(x.Year - meanYear, 2));

        if (denominator <= 0) throw new InsufficientForecastDataException("Historical years must be distinct.");

        var slope = numerator / denominator;
        return year => meanPopulation + slope * (year - meanYear);
    }
}
