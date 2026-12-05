using Microsoft.EntityFrameworkCore;
using Teretana.Domain.Entities;
using Teretana.Domain.Interfaces;

namespace Teretana.Data.Repositories;

public class TreningRepository : Repository<Trening>, ITreningRepository
{
    public TreningRepository(TeretanaDbContext db) : base(db) { }

    public async Task<int> BrojPrijavaAsync(int treningId, CancellationToken ct = default)
        => await Db.Prijave.CountAsync(p => p.TreningId == treningId, ct);
}
