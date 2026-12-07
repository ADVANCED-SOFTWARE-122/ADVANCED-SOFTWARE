
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.History;

namespace Qaryati.Application.HistoryTimeline.Validation;

public sealed class VillageTimelineValidator : AbstractValidator<VillageTimelineRequest>
{
    public VillageTimelineValidator()
    {
        RuleFor(x => x.Strategy).Must(x => x is "decade" or "gap");
        RuleFor(x => x.FromYear).Must(x => !x.HasValue || x.Value is >= 1 and <= 9999);
        RuleFor(x => x.ToYear).Must(x => !x.HasValue || x.Value is >= 1 and <= 9999);
        RuleFor(x => x.GapYears).InclusiveBetween(1, 200);
        RuleFor(x => x).Must(x => !x.FromYear.HasValue || !x.ToYear.HasValue || x.FromYear <= x.ToYear)
            .WithMessage("FromYear cannot exceed ToYear.");
    }
}
