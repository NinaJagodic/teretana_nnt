using MediatR;
using Teretana.Domain.Entities;
using Teretana.Domain.Interfaces;

namespace Teretana.Application.Clanovi.Queries;

public class GetClanQueryHandler : IRequestHandler<GetClanQuery, ClanDto?>
{
    private readonly IUnitOfWork _uow;

    public GetClanQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<ClanDto?> Handle(GetClanQuery request, CancellationToken ct)
    {
        var clan = await _uow.Clanovi.GetByIdAsync(request.Id, ct);
        if (clan is null) return null;

        return clan switch
        {
            StudentskiClan s => new ClanDto(s.Id, s.Ime, s.Prezime, s.Email,
                s.DatumUclanjenja, "Student", s.Fakultet, s.Popust),
            _ => new ClanDto(clan.Id, clan.Ime, clan.Prezime, clan.Email,
                clan.DatumUclanjenja, "Redovan", null, null)
        };
    }
}