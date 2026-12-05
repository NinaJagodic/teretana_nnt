using FluentValidation;

namespace Teretana.Application.Treninzi.Commands;

public class PrijaviClanaCommandValidator : AbstractValidator<PrijaviClanaCommand>
{
    public PrijaviClanaCommandValidator()
    {
        RuleFor(x => x.TreningId).GreaterThan(0);
        RuleFor(x => x.ClanId).GreaterThan(0);
    }
}