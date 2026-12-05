using MediatR;
using Teretana.Domain.Entities;

namespace Teretana.Application.Uplate.Commands;

public record CreateUplataCommand(int ClanId, decimal Iznos, StatusUplate Status, DateTime? Datum)
    : IRequest<int>;