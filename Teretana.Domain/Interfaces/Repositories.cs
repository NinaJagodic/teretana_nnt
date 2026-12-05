using Teretana.Domain.Entities;

namespace Teretana.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    void Remove(T entity);
}

public interface IUplataRepository : IRepository<Uplata>
{
    Task<List<Uplata>> GetByStatusAndPeriodAsync(
        StatusUplate status, DateTime od, DateTime @do, CancellationToken ct = default);
}

public interface IClanRepository : IRepository<Clan>
{
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
}

public interface ITreningRepository : IRepository<Trening>
{
    Task<int> BrojPrijavaAsync(int treningId, CancellationToken ct = default);
}

public interface IPrijavaRepository
{
    Task<bool> ExistsAsync(int clanId, int treningId, CancellationToken ct = default);
    Task AddAsync(PrijavaNaTrening prijava, CancellationToken ct = default);
}

public interface IUnitOfWork
{
    IUplataRepository Uplate { get; }
    IClanRepository Clanovi { get; }
    ITreningRepository Treninzi { get; }
    IPrijavaRepository Prijave { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}