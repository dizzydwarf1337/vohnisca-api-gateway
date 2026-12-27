using Application.Core.Validation;
using FluentValidation;

namespace Application.Commands.User.Campaign.Card.CreateNpcCard;

public class CreateNpcCardCommandValidator : AbstractValidator<CreateNpcCardCommand>
{
    public CreateNpcCardCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.RefId).NotEqual(Guid.Empty);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Content).MaximumLength(100000);
        RuleFor(x => x.GmNote).MaximumLength(2000);
        RuleFor(x => x.ContentFormat).Must(ContentFormats.IsKnown)
            .WithMessage("ContentFormat must be 'text' or 'html'.");
    }
}