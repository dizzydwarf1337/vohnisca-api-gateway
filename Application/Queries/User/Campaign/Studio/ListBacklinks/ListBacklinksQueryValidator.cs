using FluentValidation;

namespace Application.Queries.User.Campaign.Studio.ListBacklinks;

public class ListBacklinksQueryValidator : AbstractValidator<ListBacklinksQuery>
{
    public ListBacklinksQueryValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.TargetType).Must(t => t is "note" or "chapter");
        RuleFor(x => x.TargetId).NotEmpty();
    }
}
