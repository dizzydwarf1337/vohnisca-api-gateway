using FluentValidation;

namespace Application.Commands.User.Campaign.Shop.SellPersonalItem;

public class SellPersonalItemCommandValidator : AbstractValidator<SellPersonalItemCommand>
{
    public SellPersonalItemCommandValidator()
    {
        RuleFor(x => x.CardId).NotEmpty();
        RuleFor(x => x.CharacterId).NotEmpty();
        RuleFor(x => x.ItemRefId).NotEmpty();
        RuleFor(x => x.Quantity).InclusiveBetween(1, 1000000);
    }
}

