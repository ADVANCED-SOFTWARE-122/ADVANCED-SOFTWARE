
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.PopulationForecasting;

namespace Qaryati.Application.PopulationForecasting.Validation;

public sealed class PopulationForecastValidator : AbstractValidator<PopulationForecastRequest>
{
    public PopulationForecastValidator()
    {
        RuleFor(x => x.Strategy).Must(x => x is "linear" or "exponential");
        RuleFor(x => x.HorizonYears).InclusiveBetween(1, 30);
        RuleFor(x => x.FromYear).Must(x => x is null || x.Value is >= 1 and <= 2200);
        RuleFor(x => x.ToYear).Must(x => x is null || x.Value is >= 1 and <= 2200);
        RuleFor(x => x).Must(x => !x.FromYear.HasValue || !x.ToYear.HasValue || x.FromYear <= x.ToYear).WithMessage("FromYear cannot exceed ToYear.");
    }
}
