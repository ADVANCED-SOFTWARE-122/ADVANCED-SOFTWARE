
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.PopulationForecasting;
using Qaryati.Contracts.DTO.Responses.PopulationForecasting;

namespace Qaryati.Application.PopulationForecasting;

public sealed class PopulationForecastService(IPopulationForecastRepository repository,
    IEnumerable<IPopulationForecastStrategy> strategies, IValidator<PopulationForecastRequest> validator) : IPopulationForecastService
{
    private readonly IReadOnlyDictionary<string, IPopulationForecastStrategy> _strategies =
        strategies.ToDictionary(x => x.Key, StringComparer.OrdinalIgnoreCase);

    public async Task<PopulationForecastResponse> ForecastAsync(int villageId, PopulationForecastRequest request, CancellationToken ct = default)
    {
        await validator.ValidateAndThrowAsync(request, ct);
        if (villageId <= 0) throw new ForecastVillageNotFoundException(villageId);

        var snapshot = await repository.GetAsync(villageId, ct);
        var village = snapshot.Village ?? throw new ForecastVillageNotFoundException(villageId);

        var records = snapshot.Records.Where(x => x.Year is >= 1 and <= 2200 && x.Population >= 0 &&
                (!request.FromYear.HasValue || x.Year >= request.FromYear.Value) &&
                (!request.ToYear.HasValue || x.Year <= request.ToYear.Value))
            .GroupBy(x => x.Year).Select(x => x.OrderByDescending(r => r.Id).First())
            .OrderBy(x => x.Year).Select(x => new ForecastPoint(x.Year, x.Population)).ToArray();

        if (records.Length < 2) throw new InsufficientForecastDataException("At least two distinct historical years are required.");
        if (records[^1].Year > 2200 - request.HorizonYears)
            throw new ValidationException("Forecast extends beyond supported year 2200.");

        var strategy = _strategies[request.Strategy];
        var predict = strategy.Fit(records);
        var forecast = new List<ForecastPredictionPoint>();

        for (var year = records[^1].Year + 1; year <= records[^1].Year + request.HorizonYears; year++)
        {
            ct.ThrowIfCancellationRequested();
            forecast.Add(new ForecastPredictionPoint(year, RoundPopulation(predict(year))));
        }

        var actual = new List<double>();
        var predicted = new List<double>();

        for (var i = 2; i < records.Length; i++)
        {
            ct.ThrowIfCancellationRequested();
            var train = records[..i];

            if (strategy.Key == "exponential" && train.Any(x => x.Population <= 0)) break;

            var model = strategy.Fit(train);
            var estimate = model(records[i].Year);
            if (!double.IsFinite(estimate)) continue;

            actual.Add(records[i].Population);
            predicted.Add(Math.Max(0, estimate));
        }

        var accuracy = Accuracy(actual, predicted);

        return new PopulationForecastResponse(village.Id, village.Name, strategy.Key, records[0].Year,
            records[^1].Year, records.Length, records.Select(x => new ForecastHistoryPoint(x.Year, (int)x.Population)).ToArray(),
            forecast, accuracy);
    }

    private static ForecastAccuracyResponse Accuracy(IReadOnlyList<double> actual, IReadOnlyList<double> predicted)
    {
        if (actual.Count == 0) return new ForecastAccuracyResponse(0, null, null, null);

        var mae = actual.Zip(predicted).Average(pair => Math.Abs(pair.First - pair.Second));
        var rmse = Math.Sqrt(actual.Zip(predicted).Average(pair => Math.Pow(pair.First - pair.Second, 2)));
        var positive = actual.Zip(predicted).Where(pair => pair.First > 0).ToArray();
        double? mape = positive.Length == 0 ? null : 100 * positive.Average(pair => Math.Abs(pair.First - pair.Second) / pair.First);

        return new ForecastAccuracyResponse(actual.Count, Math.Round(mae, 3), Math.Round(rmse, 3),
            mape.HasValue ? Math.Round(mape.Value, 3) : null);
    }

    private static long RoundPopulation(double value)
    {
        if (!double.IsFinite(value)) throw new InsufficientForecastDataException("Forecast produced a non-finite number.");
        return (long)Math.Round(Math.Clamp(value, 0, long.MaxValue), MidpointRounding.AwayFromZero);
    }
}
