
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.Clustering;

namespace Qaryati.Application.Clustering.Validation;

public sealed class ClusterVillagesValidator : AbstractValidator<ClusterVillagesRequest>
{
    public ClusterVillagesValidator()
    {
        RuleFor(x => x.Algorithm).Must(x => x is "dbscan" or "kmeans");
        RuleFor(x => x.Governorate).MaximumLength(200);
        RuleFor(x => x.EpsilonKm).Must(x => double.IsFinite(x) && x > 0 && x <= 500);
        RuleFor(x => x.MinPoints).InclusiveBetween(2, 100);
        RuleFor(x => x.K).InclusiveBetween(1, 50);
        RuleFor(x => x.MaxIterations).InclusiveBetween(1, 500);
    }
}
