
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.Facilities;

namespace Qaryati.Application.Validation;

public class CreatePublicFacilityValidator
    : AbstractValidator<CreatePublicFacilityRequest>
{
    public CreatePublicFacilityValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Facility name is required.")
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Facility name cannot contain only whitespace.")
            .MaximumLength(200)
            .WithMessage("Facility name must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .WithMessage("Description must not exceed 2000 characters.");

        RuleFor(x => x.Type)
            .NotNull()
            .WithMessage("Facility type is required.")
            .IsInEnum()
            .WithMessage("Invalid facility type.");

        RuleFor(x => x.LocationDescription)
            .MaximumLength(500)
            .WithMessage("Location description must not exceed 500 characters.");

        RuleFor(x => x.Latitude)
            .Must(latitude =>
                !latitude.HasValue ||
                (double.IsFinite(latitude.Value) &&
                 latitude.Value >= -90 &&
                 latitude.Value <= 90))
            .WithMessage("Latitude must be between -90 and 90.");

        RuleFor(x => x.Longitude)
            .Must(longitude =>
                !longitude.HasValue ||
                (double.IsFinite(longitude.Value) &&
                 longitude.Value >= -180 &&
                 longitude.Value <= 180))
            .WithMessage("Longitude must be between -180 and 180.");

        RuleFor(x => x)
            .Must(x =>
                x.Latitude.HasValue == x.Longitude.HasValue)
            .WithMessage(
                "Latitude and longitude must both be provided or both be null.");
    }
}
