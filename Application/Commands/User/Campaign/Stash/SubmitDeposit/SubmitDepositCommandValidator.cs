using FluentValidation;

namespace Application.Commands.User.Campaign.Stash.SubmitDeposit;

public class SubmitDepositCommandValidator : AbstractValidator<SubmitDepositCommand>
{
    public SubmitDepositCommandValidator()
    {
        RuleFor(x => x.StashId).NotEmpty();
        RuleFor(x => x.CharacterId).NotEmpty();
        RuleFor(x => x.ItemRefId).NotEmpty();
        RuleFor(x => x.Quantity).InclusiveBetween(1, 1000000);
        RuleFor(x => x.IdempotencyKey).Must(key => Guid.TryParse(key, out _)).WithMessage("Idempotency-Key must be a UUID");
    }
}
