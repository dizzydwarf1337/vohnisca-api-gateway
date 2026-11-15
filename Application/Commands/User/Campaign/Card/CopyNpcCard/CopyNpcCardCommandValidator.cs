using FluentValidation;

namespace Application.Commands.User.Campaign.Card.CopyNpcCard;

public class CopyNpcCardCommandValidator : AbstractValidator<CopyNpcCardCommand>
{
    public CopyNpcCardCommandValidator()
    {
        RuleFor(x => x.CardId).NotEmpty();
        RuleFor(x => x.ChapterId).NotEmpty().When(x => x.ChapterId.HasValue);
    }
}
