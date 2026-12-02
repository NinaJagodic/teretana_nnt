using Microsoft.EntityFrameworkCore;
using Teretana.Domain.Entities;
using Teretana.Domain.Interfaces;

namespace Teretana.Data.Repositories;

public class UplataRepository : Repository<Uplata>, IUplataRepository
{
    public UplataRepository(TeretanaDbContext db) : base(db) { }

    public async Task<List<Uplata>> GetByStatusAndPeriodAsync(
        StatusUplate status, DateTime od, DateTime @do, CancellationToken ct = default)
    {
        return await Db.Uplate
            .AsNoTracking()
            .Where(u => u.Status == status && u.Datum >= od && u.Datum < @do)
            .OrderBy(u => u.Datum)
            .ToListAsync(ct);
    }
}