using MediatR;
using Teretana.Domain.Entities;
using Teretana.Domain.Interfaces;

namespace Teretana.Application.Clanovi.Commands;

public class CreateClanCommandHandler : IRequestHandler<CreateClanCommand, int>
{
    private readonly IUnitOfWork _uow;

    public CreateClanCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<int> Handle(CreateClanCommand request, CancellationToken ct)
    {
        Clan clan = request.Tip == TipClana.Student
            ? new StudentskiClan
            {
                Fakultet = request.Fakultet!,
                Popust = request.Popust!.Value
            }
            : new RedovanClan();

        clan.Ime = request.Ime;
        clan.Prezime = request.Prezime;
        clan.Email = request.Email;
        clan.DatumUclanjenja = DateTime.UtcNow;

        await _uow.Clanovi.AddAsync(clan, ct);
        await _uow.SaveChangesAsync(ct);
        return clan.Id;
    }
}