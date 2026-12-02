using Microsoft.EntityFrameworkCore;
using Teretana.Domain.Entities;
using Teretana.Domain.Interfaces;

namespace Teretana.Data.Repositories;

public class ClanRepository : Repository<Clan>, IClanRepository
{
    public ClanRepository(TeretanaDbContext db) : base(db) { }

    public async Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        => await Db.Clanovi.AsNoTracking().AnyAsync(c => c.Email == email, ct);
}