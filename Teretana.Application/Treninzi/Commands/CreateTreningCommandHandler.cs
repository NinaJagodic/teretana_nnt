using MediatR;
using Teretana.Domain.Entities;
using Teretana.Domain.Interfaces;

namespace Teretana.Application.Treninzi.Commands;

public class CreateTreningCommandHandler : IRequestHandler<CreateTreningCommand, int>
{
    private readonly IUnitOfWork _uow;

    public CreateTreningCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<int> Handle(CreateTreningCommand request, CancellationToken ct)
    {
        var trening = new Trening
        {
            Naziv = request.Naziv,
            Trener = request.Trener,
            Kapacitet = request.Kapacitet,
            TerminPocetka = request.TerminPocetka
        };

        await _uow.Treninzi.AddAsync(trening, ct);
        await _uow.SaveChangesAsync(ct);
        return trening.Id;
    }
}