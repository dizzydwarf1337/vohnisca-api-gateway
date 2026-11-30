using FluentValidation;

namespace Application.Queries.User.Campaign.Shop.ListShopPurchases;

public class ListShopPurchasesQueryValidator : AbstractValidator<ListShopPurchasesQuery>
{
    public ListShopPurchasesQueryValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

