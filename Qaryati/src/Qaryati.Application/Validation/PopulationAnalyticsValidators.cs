
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.PopulationAnalytics;

namespace Qaryati.Application.PopulationAnalytics.Validation;

public sealed class PopulationAnalyticsValidator : AbstractValidator<PopulationAnalyticsRequest>
{
    public PopulationAnalyticsValidator()
    {
        RuleFor(x => x.Strategy).Must(x => x is "interval" or "annualized");
        RuleFor(x => x.FromYear).Must(x => !x.HasValue || x.Value is >= 1 and <= 2200);
        RuleFor(x => x.ToYear).Must(x => !x.HasValue || x.Value is >= 1 and <= 2200);
        RuleFor(x => x).Must(x => !x.FromYear.HasValue || !x.ToYear.HasValue || x.FromYear <= x.ToYear).WithMessage("FromYear must not be greater than ToYear.");
    }
}

public sealed class ComparePopulationGrowthValidator : AbstractValidator<ComparePopulationGrowthRequest>
{
    public ComparePopulationGrowthValidator()
    {
        RuleFor(x => x.VillageIds).NotNull().Must(ids => ids is { Count: >= 2 and <= 20 } && ids.All(id => id > 0) && ids.Distinct().Count() == ids.Count).WithMessage("Supply 2 to 20 distinct, positive village IDs.");
        RuleFor(x => x.Strategy).Must(x => x is "interval" or "annualized");
        RuleFor(x => x.FromYear).Must(x => !x.HasValue || x.Value is >= 1 and <= 2200);
        RuleFor(x => x.ToYear).Must(x => !x.HasValue || x.Value is >= 1 and <= 2200);
        RuleFor(x => x).Must(x => !x.FromYear.HasValue || !x.ToYear.HasValue || x.FromYear <= x.ToYear).WithMessage("FromYear must not be greater than ToYear.");
    }
}
