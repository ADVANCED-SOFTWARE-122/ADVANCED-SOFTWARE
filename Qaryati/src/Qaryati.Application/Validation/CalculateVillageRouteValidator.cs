using FluentValidation;
using Qaryati.Contracts.DTO.Requests.Geography;

namespace Qaryati.Application.Validation;

public class CalculateVillageRouteValidator
    : AbstractValidator<CalculateVillageRouteRequest>
{
    public CalculateVillageRouteValidator()
    {
        RuleFor(request => request.OriginLatitude)
            .InclusiveBetween(-90, 90)
            .WithMessage("Latitude must be between -90 and 90.");

        RuleFor(request => request.OriginLongitude)
            .InclusiveBetween(-180, 180)
            .WithMessage("Longitude must be between -180 and 180.");
    }
}
