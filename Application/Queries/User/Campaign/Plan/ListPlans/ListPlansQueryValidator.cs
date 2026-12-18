using FluentValidation;

namespace Application.Queries.User.Campaign.Plan.ListPlans;

public class ListPlansQueryValidator : AbstractValidator<ListPlansQuery>
{
    public ListPlansQueryValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.Page).GreaterThan(0).When(x => x.Page is not null);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).When(x => x.PageSize is not null);
        RuleFor(x => x.SortBy).Must(s => s is null or "updatedAt" or "title");
        RuleFor(x => x.SortDir).Must(s => s is null or "asc" or "desc");
    }
}
