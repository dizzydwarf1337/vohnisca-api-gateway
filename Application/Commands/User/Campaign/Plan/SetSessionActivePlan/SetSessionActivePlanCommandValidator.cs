using FluentValidation;

namespace Application.Commands.User.Campaign.Plan.SetSessionActivePlan;

public class SetSessionActivePlanCommandValidator : AbstractValidator<SetSessionActivePlanCommand>
{
    public SetSessionActivePlanCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.SessionId).NotEmpty();
        RuleFor(x => x.IdempotencyKey).Must(key => Guid.TryParse(key, out _)).WithMessage("Idempotency-Key must be a UUID");
    }
}
