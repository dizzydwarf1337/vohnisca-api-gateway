using FluentValidation;

namespace Application.Queries.User.Campaign.Permission.ListPermissionChanges;

public class ListPermissionChangesQueryValidator : AbstractValidator<ListPermissionChangesQuery>
{
    public ListPermissionChangesQueryValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.Page).GreaterThan(0).When(x => x.Page.HasValue);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).When(x => x.PageSize.HasValue);
    }
}
