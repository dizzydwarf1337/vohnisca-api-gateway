using FluentValidation;

namespace Application.Commands.User.Character.RestCharacter;

public class RestCharacterCommandValidator : AbstractValidator<RestCharacterCommand>
{
    public RestCharacterCommandValidator()
    {
        RuleFor(x => x.CharacterId).NotEmpty();
        RuleFor(x => x.ExpectedVersion).GreaterThanOrEqualTo(0);
        RuleFor(x => x.HitDice).Empty().When(x => x.LongRest);
        RuleForEach(x => x.HitDice).Must(die => die is 6 or 8 or 10 or 12)
            .WithMessage("Choose the die size of a class hit die").WithErrorCode("character.hit-die-size");
    }
}
