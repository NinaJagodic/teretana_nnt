using MediatR;

namespace Teretana.Application.Treninzi.Commands;

public record PrijaviClanaCommand(int TreningId, int ClanId) : IRequest;