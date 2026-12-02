
namespace Qaryati.Application.PopulationAnalytics.Strategies;

public sealed class AnnualizedGrowthStrategy : IPopulationGrowthStrategy
{
    public string Key => "annualized";

    public double? Calculate(int startingPopulation, int endingPopulation, int years)
    {
        if (years <= 0) throw new ArgumentOutOfRangeException(nameof(years));
        if (startingPopulation < 0 || endingPopulation < 0) throw new ArgumentOutOfRangeException(nameof(startingPopulation));
        if (startingPopulation == 0) return null;

        return 100d * (Math.Pow((double)endingPopulation / startingPopulation, 1d / years) - 1);
    }
}
