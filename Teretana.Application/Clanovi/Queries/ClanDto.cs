namespace Teretana.Application.Clanovi.Queries;

public record ClanDto(
    int Id, string Ime, string Prezime, string Email,
    DateTime DatumUclanjenja, string Tip, string? Fakultet, decimal? Popust);