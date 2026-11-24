using FluentValidation;

namespace Application.Commands.User.Campaign.Stash.DecideDeposit;

public class DecideDepositCommandValidator : AbstractValidator<DecideDepositCommand>
{
    public DecideDepositCommandValidator() => RuleFor(x => x.DepositId).NotEmpty();
}
