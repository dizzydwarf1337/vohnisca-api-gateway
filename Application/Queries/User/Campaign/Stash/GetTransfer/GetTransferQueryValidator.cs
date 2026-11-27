using FluentValidation;

namespace Application.Queries.User.Campaign.Stash.GetTransfer;

public class GetTransferQueryValidator : AbstractValidator<GetTransferQuery>
{
    public GetTransferQueryValidator() => RuleFor(x => x.ReceiptId).NotEmpty();
}
