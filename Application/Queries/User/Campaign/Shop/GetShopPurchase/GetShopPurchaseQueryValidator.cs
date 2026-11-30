using FluentValidation;

namespace Application.Queries.User.Campaign.Shop.GetShopPurchase;

public class GetShopPurchaseQueryValidator : AbstractValidator<GetShopPurchaseQuery>
{
    public GetShopPurchaseQueryValidator()
    {
        RuleFor(x => x.PurchaseId).NotEmpty();
    }
}

