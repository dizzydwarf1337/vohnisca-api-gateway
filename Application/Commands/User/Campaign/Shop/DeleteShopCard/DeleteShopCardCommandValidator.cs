using FluentValidation;

namespace Application.Commands.User.Campaign.Shop.DeleteShopCard;

public class DeleteShopCardCommandValidator : AbstractValidator<DeleteShopCardCommand>
{
    public DeleteShopCardCommandValidator()
    {
        RuleFor(x => x.CardId).NotEmpty();
    }
}

