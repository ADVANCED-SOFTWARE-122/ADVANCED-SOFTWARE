
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.PopulationDensity;

namespace Qaryati.Application.PopulationDensity.Validation;

public sealed class VillageDensityValidator : AbstractValidator<VillageDensityRequest>
{
    public VillageDensityValidator()
    {
        RuleFor(x => x.Strategy).Must(x => x is "exact" or "as-of");
        RuleFor(x => x.Year).Must(x => !x.HasValue || x.Value is >= 1 and <= 2200);
        RuleFor(x => x).Must(x => x.Strategy != "exact" || x.Year.HasValue).WithMessage("Year is required for exact matching.");
    }
}

public sealed class CompareVillageDensityValidator : AbstractValidator<CompareVillageDensityRequest>
{
    public CompareVillageDensityValidator()
    {
        RuleFor(x => x.VillageIds).NotNull().Must(ids => ids is { Count: >= 2 and <= 50 } && ids.All(id => id > 0) && ids.Distinct().Count() == ids.Count).WithMessage("Supply 2 to 50 distinct positive village IDs.");
        RuleFor(x => x.Strategy).Must(x => x is "exact" or "as-of");
        RuleFor(x => x.Year).Must(x => !x.HasValue || x.Value is >= 1 and <= 2200);
        RuleFor(x => x).Must(x => x.Strategy != "exact" || x.Year.HasValue).WithMessage("Year is required for exact matching.");
    }
}
