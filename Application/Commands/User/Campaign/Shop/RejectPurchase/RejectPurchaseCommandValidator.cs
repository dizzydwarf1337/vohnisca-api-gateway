using FluentValidation;

namespace Application.Commands.User.Campaign.Shop.RejectPurchase;

public class RejectPurchaseCommandValidator : AbstractValidator<RejectPurchaseCommand>
{
    public RejectPurchaseCommandValidator()
    {
        RuleFor(x => x.PurchaseId).NotEmpty();
        RuleFor(x => x.Reason).MaximumLength(500);
    }
}

