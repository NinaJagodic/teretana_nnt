using MediatR;
using Teretana.Domain.Interfaces;

namespace Teretana.Application.Uplate.Queries;

public class GetUplateQueryHandler : IRequestHandler<GetUplateQuery, List<UplataDto>>
{
    private readonly IUnitOfWork _uow;

    public GetUplateQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<List<UplataDto>> Handle(GetUplateQuery request, CancellationToken ct)
    {
        var uplate = await _uow.Uplate.GetByStatusAndPeriodAsync(
            request.Status, request.Od, request.Do, ct);

        return uplate
            .Select(u => new UplataDto(u.Id, u.ClanId, u.Datum, u.Status, u.Iznos))
            .ToList();
    }
}