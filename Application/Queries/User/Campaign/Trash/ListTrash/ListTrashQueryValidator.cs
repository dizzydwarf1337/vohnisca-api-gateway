using FluentValidation;

namespace Application.Queries.User.Campaign.Trash.ListTrash;

public class ListTrashQueryValidator : AbstractValidator<ListTrashQuery>
{
    public ListTrashQueryValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
    }
}
