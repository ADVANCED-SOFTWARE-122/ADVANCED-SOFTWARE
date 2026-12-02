
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.GeoAnomalies;

namespace Qaryati.Application.GeoAnomalies.Validation;

public sealed class DetectGeoAnomaliesValidator : AbstractValidator<DetectGeoAnomaliesRequest>
{
    public DetectGeoAnomaliesValidator()
    {
        RuleFor(x => x.Strategy).Must(x => x is "all" or "invalid" or "duplicate" or "isolated" or "outlier");
        RuleFor(x => x.Governorate).MaximumLength(200);
        RuleFor(x => x.DuplicateRadiusMeters).Must(x => double.IsFinite(x) && x > 0 && x <= 1000);
        RuleFor(x => x.IsolationDistanceKm).Must(x => double.IsFinite(x) && x > 0 && x <= 500);
        RuleFor(x => x.OutlierMultiplier).Must(x => double.IsFinite(x) && x >= 1 && x <= 20);
    }
}
