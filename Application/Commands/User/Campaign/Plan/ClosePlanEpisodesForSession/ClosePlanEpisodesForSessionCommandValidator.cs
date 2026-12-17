using FluentValidation;

namespace Application.Commands.User.Campaign.Plan.ClosePlanEpisodesForSession;

public class ClosePlanEpisodesForSessionCommandValidator : AbstractValidator<ClosePlanEpisodesForSessionCommand>
{
    public ClosePlanEpisodesForSessionCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.SessionId).NotEmpty();
        RuleFor(x => x.IdempotencyKey).Must(key => Guid.TryParse(key, out _)).WithMessage("Idempotency-Key must be a UUID");
        RuleFor(x => x.Outcome).Must(o => o is null or "played" or "cancelled");
    }
}
