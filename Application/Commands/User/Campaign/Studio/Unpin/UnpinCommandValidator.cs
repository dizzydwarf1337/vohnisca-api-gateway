using FluentValidation;

namespace Application.Commands.User.Campaign.Studio.Unpin;

public class UnpinCommandValidator : AbstractValidator<UnpinCommand>
{
    public UnpinCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.PinId).GreaterThan(0);
    }
}
