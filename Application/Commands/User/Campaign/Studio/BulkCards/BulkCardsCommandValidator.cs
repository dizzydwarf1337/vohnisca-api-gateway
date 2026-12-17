using FluentValidation;

namespace Application.Commands.User.Campaign.Studio.BulkCards;

public class BulkCardsCommandValidator : AbstractValidator<BulkCardsCommand>
{
    public BulkCardsCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.Action).Must(a => a is "visibility" or "chapter" or "delete");
        RuleFor(x => x.CardIds).NotNull().Must(ids => ids!.Count is >= 1 and <= 50);
        RuleFor(x => x.IsPublic).NotNull().When(x => x.Action == "visibility");
    }
}
