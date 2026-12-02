
namespace Qaryati.Application.PopulationForecasting.Strategies;

public sealed class ExponentialForecastStrategy : IPopulationForecastStrategy
{
    public string Key => "exponential";

    public Func<int, double> Fit(IReadOnlyList<ForecastPoint> records)
    {
        if (records.Count < 2) throw new InsufficientForecastDataException("Exponential regression requires at least two distinct years.");
        if (records.Any(x => x.Population <= 0))
            throw new InsufficientForecastDataException("Exponential regression requires strictly positive historical populations.");

        var meanYear = records.Average(x => (double)x.Year);
        var meanLog = records.Average(x => Math.Log(x.Population));
        var numerator = records.Sum(x => (x.Year - meanYear) * (Math.Log(x.Population) - meanLog));
        var denominator = records.Sum(x => Math.Pow(x.Year - meanYear, 2));

        if (denominator <= 0) throw new InsufficientForecastDataException("Historical years must be distinct.");

        var growth = numerator / denominator;
        return year => Math.Exp(meanLog + growth * (year - meanYear));
    }
}
