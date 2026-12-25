using System.Linq.Expressions;
using CinemaMvc.Data;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Repositories;

public class GenericRepository<T, TContext> : IGenericRepository<T>
    where T : class where TContext : DbContext
{
    protected readonly TContext Context;
    protected readonly DbSet<T> Set;

    public GenericRepository(TContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    public IQueryable<T> Query() => Set.AsNoTracking();
    public Task<List<T>> GetAllAsync() => Query().ToListAsync();
    public async Task<T?> GetByIdAsync(params object[] keys) => await Set.FindAsync(keys);
    public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate) => Query().Where(predicate).ToListAsync();
    public async Task AddAsync(T entity) => await Set.AddAsync(entity);
    public void Update(T entity) => Set.Update(entity);
    public void Remove(T entity) => Set.Remove(entity);
    public Task<int> SaveChangesAsync() => Context.SaveChangesAsync();
}

// The catalog and rentals have separate generic registrations.
public class CatalogRepository<T> : GenericRepository<T, ApplicationDbContext> where T : class
{
    public CatalogRepository(ApplicationDbContext context) : base(context) { }
}

public interface IRentalRepository<T> : IGenericRepository<T> where T : class { }

public class RentalRepository<T> : GenericRepository<T, RentalDbContext>, IRentalRepository<T> where T : class
{
    public RentalRepository(RentalDbContext context) : base(context) { }
}
