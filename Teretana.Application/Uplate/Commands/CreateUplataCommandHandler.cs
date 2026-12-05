using MediatR;
using Teretana.Application.Exceptions;
using Teretana.Domain.Entities;
using Teretana.Domain.Interfaces;

namespace Teretana.Application.Uplate.Commands;

public class CreateUplataCommandHandler : IRequestHandler<CreateUplataCommand, int>
{
    private readonly IUnitOfWork _uow;

    public CreateUplataCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<int> Handle(CreateUplataCommand request, CancellationToken ct)
    {
        var clan = await _uow.Clanovi.GetByIdAsync(request.ClanId, ct);
        if (clan is null)
            throw new NotFoundException($"Član sa Id {request.ClanId} ne postoji.");

        var uplata = new Uplata
        {
            ClanId = clan.Id,
            Datum = request.Datum ?? DateTime.UtcNow,
            Status = request.Status,
            Iznos = request.Iznos
        };

        await _uow.Uplate.AddAsync(uplata, ct);
        await _uow.SaveChangesAsync(ct);
        return uplata.Id;
    }
}