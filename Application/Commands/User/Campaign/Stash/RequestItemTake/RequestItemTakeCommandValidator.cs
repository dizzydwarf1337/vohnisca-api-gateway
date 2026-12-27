using FluentValidation;

namespace Application.Commands.User.Campaign.Stash.RequestItemTake;

public class RequestItemTakeCommandValidator : AbstractValidator<RequestItemTakeCommand>
{
    public RequestItemTakeCommandValidator()
    {
        RuleFor(x => x.CardId).NotEmpty();
        RuleFor(x => x.CharacterId).NotEmpty();
        RuleFor(x => x.Note).MaximumLength(500);
        RuleFor(x => x.IdempotencyKey).Must(key => Guid.TryParse(key, out _)).WithMessage("Idempotency-Key must be a UUID");
    }
}