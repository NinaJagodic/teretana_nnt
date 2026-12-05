using Teretana.Data.Repositories;
using Teretana.Domain.Interfaces;

namespace Teretana.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly TeretanaDbContext _db;
    private IUplataRepository? _uplate;
    private IClanRepository? _clanovi;
    private ITreningRepository? _treninzi;
    private IPrijavaRepository? _prijave;

    public UnitOfWork(TeretanaDbContext db) => _db = db;

    public IUplataRepository Uplate => _uplate ??= new UplataRepository(_db);
    public IClanRepository Clanovi => _clanovi ??= new ClanRepository(_db);
    public ITreningRepository Treninzi => _treninzi ??= new TreningRepository(_db);
    public IPrijavaRepository Prijave => _prijave ??= new PrijavaRepository(_db);

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}