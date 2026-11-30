
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.Geography;

namespace Qaryati.Application.Validation;

public sealed class GeoSearchVillagesValidator : AbstractValidator<GeoSearchVillagesRequest>
{
    public GeoSearchVillagesValidator()
    {
        RuleFor(x => x.Latitude).Must(x => double.IsFinite(x) && x >= -90 && x <= 90);
        RuleFor(x => x.Longitude).Must(x => double.IsFinite(x) && x >= -180 && x <= 180);
        RuleFor(x => x.RadiusKm).Must(x => double.IsFinite(x) && x > 0 && x <= 200);
        RuleFor(x => x.Page).InclusiveBetween(1, 100000);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.MinElevation).Must(x => !x.HasValue || double.IsFinite(x.Value));
        RuleFor(x => x.MaxElevation).Must(x => !x.HasValue || double.IsFinite(x.Value));
        RuleFor(x => x).Must(x => !x.MinElevation.HasValue || !x.MaxElevation.HasValue || x.MinElevation <= x.MaxElevation).WithMessage("MinElevation cannot exceed MaxElevation.");
        RuleFor(x => x.Governorate).MaximumLength(200);
    }
}
