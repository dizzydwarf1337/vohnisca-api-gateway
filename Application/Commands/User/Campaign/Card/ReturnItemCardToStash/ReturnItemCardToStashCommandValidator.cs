using FluentValidation;

namespace Application.Commands.User.Campaign.Card.ReturnItemCardToStash;

public class ReturnItemCardToStashCommandValidator : AbstractValidator<ReturnItemCardToStashCommand>
{
    public ReturnItemCardToStashCommandValidator()
    {
        RuleFor(x => x.CardId).NotEmpty();
        RuleFor(x => x.IdempotencyKey).Must(key => Guid.TryParse(key, out _)).WithMessage("Idempotency-Key must be a UUID");
    }
}
