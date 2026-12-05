using FluentValidation;

namespace Teretana.Application.Uplate.Commands;

public class CreateUplataCommandValidator : AbstractValidator<CreateUplataCommand>
{
    public CreateUplataCommandValidator()
    {
        RuleFor(x => x.ClanId).GreaterThan(0);
        RuleFor(x => x.Iznos).GreaterThan(0).LessThanOrEqualTo(1_000_000);
        RuleFor(x => x.Status).IsInEnum();
    }
}