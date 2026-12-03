using MediatR;

namespace Teretana.Application.Clanovi.Commands;

public enum TipClana { Redovan, Student }

public record CreateClanCommand(
    string Ime,
    string Prezime,
    string Email,
    TipClana Tip,
    string? Fakultet,
    decimal? Popust) : IRequest<int>;