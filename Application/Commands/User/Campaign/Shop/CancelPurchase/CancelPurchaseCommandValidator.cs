using FluentValidation;

namespace Application.Commands.User.Campaign.Shop.CancelPurchase;

public class CancelPurchaseCommandValidator : AbstractValidator<CancelPurchaseCommand>
{
    public CancelPurchaseCommandValidator()
    {
        RuleFor(x => x.PurchaseId).NotEmpty();
    }
}

