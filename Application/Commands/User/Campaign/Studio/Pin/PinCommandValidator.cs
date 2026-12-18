using FluentValidation;

namespace Application.Commands.User.Campaign.Studio.Pin;

public class PinCommandValidator : AbstractValidator<PinCommand>
{
    public PinCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.TargetType).Must(t => t is "card" or "chapter" or "plan");
        RuleFor(x => x.TargetId).NotEmpty();
    }
}
