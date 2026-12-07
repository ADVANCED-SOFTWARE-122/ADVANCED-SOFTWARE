
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.Heritage;

namespace Qaryati.Application.Validation;

public class CreateHeritageSiteValidator
    : AbstractValidator<CreateHeritageSiteRequest>
{
    public CreateHeritageSiteValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Heritage site name is required.")
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Heritage site name cannot contain only whitespace.")
            .MaximumLength(150)
            .WithMessage("Heritage site name must not exceed 150 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Description must not exceed 1000 characters.");

        RuleFor(x => x.Type)
            .IsInEnum()
            .WithMessage("Invalid heritage site type.");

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
