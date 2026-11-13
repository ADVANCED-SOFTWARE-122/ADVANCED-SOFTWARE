
using FluentValidation;
using Qaryati.Application.Sources.Interfaces;
using Qaryati.Contracts.DTO.Requests.History;

namespace Qaryati.Application.Validation.History;

public class UpdateHistoricalEventValidator : AbstractValidator<UpdateHistoricalEventRequest>
{
    public UpdateHistoricalEventValidator(IInformationSourceRepository sourceRepository)
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Event title is required.")
            .MaximumLength(200)
            .WithMessage("Event title must not exceed 200 characters.")
            .Must(title => !string.IsNullOrWhiteSpace(title))
            .WithMessage("Event title cannot contain only whitespace.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Event description is required.")
            .MaximumLength(3000)
            .WithMessage(
                "Event description must not exceed 3000 characters.")
            .Must(description =>
                !string.IsNullOrWhiteSpace(description))
            .WithMessage(
                "Event description cannot contain only whitespace.");

        RuleFor(x => x.SourceId)
            .GreaterThan(0)
            .When(x => x.SourceId.HasValue)
            .WithMessage("Source ID must be positive.");

        RuleFor(x => x.SourceId)
            .MustAsync(async (sourceId, cancellationToken) =>
                !sourceId.HasValue ||
                await sourceRepository.ExistsAsync(sourceId.Value))
            .When(x => x.SourceId > 0)
            .WithMessage("The specified information source does not exist.");
    }
}
