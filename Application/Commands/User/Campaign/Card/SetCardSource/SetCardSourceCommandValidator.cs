using FluentValidation;

namespace Application.Commands.User.Campaign.Card.SetCardSource;

public class SetCardSourceCommandValidator : AbstractValidator<SetCardSourceCommand>
{
    public SetCardSourceCommandValidator()
    {
        RuleFor(x => x.CardId).NotEmpty();
        RuleFor(x => x.RefId).NotEmpty();
    }
}
