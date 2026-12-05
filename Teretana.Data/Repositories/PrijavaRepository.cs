using Microsoft.EntityFrameworkCore;
using Teretana.Domain.Entities;
using Teretana.Domain.Interfaces;

namespace Teretana.Data.Repositories;

public class PrijavaRepository : IPrijavaRepository
{
    private readonly TeretanaDbContext _db;

    public PrijavaRepository(TeretanaDbContext db) => _db = db;

    public async Task<bool> ExistsAsync(int clanId, int treningId, CancellationToken ct = default)
        => await _db.Prijave.AnyAsync(p => p.ClanId == clanId && p.TreningId == treningId, ct);

    public async Task AddAsync(PrijavaNaTrening prijava, CancellationToken ct = default)
        => await _db.Prijave.AddAsync(prijava, ct);
}