using MediatR;
using Teretana.Application.Exceptions;
using Teretana.Domain.Entities;
using Teretana.Domain.Interfaces;

namespace Teretana.Application.Treninzi.Commands;

public class PrijaviClanaCommandHandler : IRequestHandler<PrijaviClanaCommand>
{
    private readonly IUnitOfWork _uow;

    public PrijaviClanaCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(PrijaviClanaCommand request, CancellationToken ct)
    {
        var trening = await _uow.Treninzi.GetByIdAsync(request.TreningId, ct)
            ?? throw new NotFoundException($"Trening {request.TreningId} ne postoji.");

        var clan = await _uow.Clanovi.GetByIdAsync(request.ClanId, ct)
            ?? throw new NotFoundException($"Član {request.ClanId} ne postoji.");

        if (await _uow.Prijave.ExistsAsync(clan.Id, trening.Id, ct))
            throw new ConflictException("Član je već prijavljen na ovaj trening.");

        var broj = await _uow.Treninzi.BrojPrijavaAsync(trening.Id, ct);
        if (broj >= trening.Kapacitet)
            throw new ConflictException("Trening je popunjen.");

        await _uow.Prijave.AddAsync(new PrijavaNaTrening
        {
            ClanId = clan.Id,
            TreningId = trening.Id,
            DatumPrijave = DateTime.UtcNow
        }, ct);

        await _uow.SaveChangesAsync(ct);
    }
}