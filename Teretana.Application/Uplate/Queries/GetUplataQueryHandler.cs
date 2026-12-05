using MediatR;
using Teretana.Domain.Interfaces;

namespace Teretana.Application.Uplate.Queries;

public class GetUplataQueryHandler : IRequestHandler<GetUplataQuery, UplataDto?>
{
    private readonly IUnitOfWork _uow;

    public GetUplataQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<UplataDto?> Handle(GetUplataQuery request, CancellationToken ct)
    {
        var u = await _uow.Uplate.GetByIdAsync(request.Id, ct);
        return u is null ? null : new UplataDto(u.Id, u.ClanId, u.Datum, u.Status, u.Iznos);
    }
}