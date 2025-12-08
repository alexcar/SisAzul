using Microsoft.EntityFrameworkCore;
using SisAzul.Domain.Interfaces;
using System.Linq.Expressions;

namespace SisAzul.Infrastructure.Database.Repositories;

public class Repository<T>(SisAzulDbContext context) : IRepository<T> where T : class, INullObject<T>
{
    private readonly SisAzulDbContext _context = context;

    public async Task<IEnumerable<T>> GetListAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken)
    {
        var result = await _context.Set<T>()
            .AsNoTracking()
            .Where(predicate)
            .ToListAsync(cancellationToken);

        return result ?? Enumerable.Empty<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        var result = await _context.Set<T>().FindAsync(id);

        return result ?? T.Empty();
    }

    public async Task<T> FirstOrDefault(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken)
    {
        var result = await _context.Set<T>()
            .AsNoTracking()
            .FirstOrDefaultAsync(predicate, cancellationToken);

        return result ?? T.Empty();
    }

    public async Task AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
    }

    public async Task UpdateAsync(T entity)
    {
        await Task.Run(() => _context.Set<T>().Update(entity));
    }

    public async Task DeleteAsync(T entity)
    {
        await Task.Run(() => _context.Set<T>().Remove(entity));
    }
}
