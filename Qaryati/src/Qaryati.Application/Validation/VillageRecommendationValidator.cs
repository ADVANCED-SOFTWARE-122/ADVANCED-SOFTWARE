
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.Recommendations;

namespace Qaryati.Application.Validation;

public sealed class VillageRecommendationValidator : AbstractValidator<VillageRecommendationRequest>
{
    public VillageRecommendationValidator()
    {
        RuleFor(x => x.Limit).InclusiveBetween(1, 50);
        RuleFor(x => x.MaxDistanceKm).Must(x => double.IsFinite(x) && x > 0 && x <= 20000);
        RuleFor(x => x.GeographicWeight).Must(ValidWeight);
        RuleFor(x => x.PopulationWeight).Must(ValidWeight);
        RuleFor(x => x.AgricultureWeight).Must(ValidWeight);
        RuleFor(x => x.HeritageWeight).Must(ValidWeight);
        RuleFor(x => x).Must(x => x.GeographicWeight + x.PopulationWeight + x.AgricultureWeight + x.HeritageWeight > 0).WithMessage("At least one weight must be positive.");
    }

    private static bool ValidWeight(double weight) => double.IsFinite(weight) && weight >= 0 && weight <= 1;
}
