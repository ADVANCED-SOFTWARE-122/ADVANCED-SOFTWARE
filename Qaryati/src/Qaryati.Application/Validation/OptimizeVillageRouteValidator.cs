
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.Routes;

namespace Qaryati.Application.Routes.Validation;

public sealed class OptimizeVillageRouteValidator : AbstractValidator<OptimizeVillageRouteRequest>
{
    public OptimizeVillageRouteValidator()
    {
        RuleFor(x => x.VillageIds).NotNull().Must(ids => ids is { Count: >= 2 and <= 8 }).WithMessage("Supply 2 to 8 village IDs.");
        RuleFor(x => x.VillageIds).Must(ids => ids is not null && ids.All(id => id > 0) && ids.Distinct().Count() == ids.Count).WithMessage("Village IDs must be positive and distinct.");
        RuleFor(x => x.StartVillageId).GreaterThan(0);
        RuleFor(x => x).Must(x => x.VillageIds?.Contains(x.StartVillageId) == true).WithMessage("StartVillageId must be included in VillageIds.");
        RuleFor(x => x.Strategy).Must(x => x is "nearest-neighbor" or "two-opt").WithMessage("Strategy must be nearest-neighbor or two-opt.");
        RuleFor(x => x.Metric).Must(x => x is "straight-line" or "driving").WithMessage("Metric must be straight-line or driving.");
    }
}
