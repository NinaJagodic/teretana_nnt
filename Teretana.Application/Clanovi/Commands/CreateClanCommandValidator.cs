using FluentValidation;
using Teretana.Domain.Interfaces;

namespace Teretana.Application.Clanovi.Commands;

public class CreateClanCommandValidator : AbstractValidator<CreateClanCommand>
{
    public CreateClanCommandValidator(IUnitOfWork uow)
    {
        RuleFor(x => x.Ime).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Prezime).NotEmpty().MaximumLength(50);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(100)
            .MustAsync(async (email, ct) => !await uow.Clanovi.EmailExistsAsync(email, ct))
            .WithMessage("Član sa ovim emailom već postoji.");

        RuleFor(x => x.Tip).IsInEnum();

        When(x => x.Tip == TipClana.Student, () =>
        {
            RuleFor(x => x.Fakultet).NotEmpty().WithMessage("Fakultet je obavezan za studentskog člana.");
            RuleFor(x => x.Popust)
                .Must(p => p is >= 0 and <= 100)
                .WithMessage("Popust mora biti između 0 i 100.");
        });
    }
}