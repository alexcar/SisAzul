using System.Linq.Expressions;

namespace SisAzul.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(Guid id);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<IEnumerable<T>> GetListAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken);
    Task<T> FirstOrDefault(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken);
}
