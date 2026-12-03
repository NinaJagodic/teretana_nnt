using MediatR;

namespace Teretana.Application.Clanovi.Queries;

public record GetClanQuery(int Id) : IRequest<ClanDto?>;