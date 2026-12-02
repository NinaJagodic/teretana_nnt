using Microsoft.EntityFrameworkCore;
using Teretana.Domain.Interfaces;

namespace Teretana.Data.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly TeretanaDbContext Db;
    protected readonly DbSet<T> Set;

    public Repository(TeretanaDbContext db)
    {
        Db = db;
        Set = db.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
        => await Set.FindAsync(new object[] { id }, ct);

    public async Task AddAsync(T entity, CancellationToken ct = default)
        => await Set.AddAsync(entity, ct);

    public void Remove(T entity) => Set.Remove(entity);
}