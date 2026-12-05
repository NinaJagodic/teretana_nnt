using MediatR;

namespace Teretana.Application.Treninzi.Commands;

public record CreateTreningCommand(string Naziv, string Trener, int Kapacitet, DateTime TerminPocetka)
    : IRequest<int>;