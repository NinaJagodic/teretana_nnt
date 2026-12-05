using FluentValidation;

namespace Teretana.Application.Treninzi.Commands;

public class CreateTreningCommandValidator : AbstractValidator<CreateTreningCommand>
{
    public CreateTreningCommandValidator()
    {
        RuleFor(x => x.Naziv).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Trener).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Kapacitet).InclusiveBetween(1, 200);
        RuleFor(x => x.TerminPocetka)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Termin mora biti u budućnosti.");
    }
}