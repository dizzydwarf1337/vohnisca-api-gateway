using FluentValidation;

namespace Application.Queries.User.Campaign.Stash.ListDeposits;

public class ListDepositsQueryValidator : AbstractValidator<ListDepositsQuery>
{
    public ListDepositsQueryValidator() => RuleFor(x => x.StashId).NotEmpty();
}
