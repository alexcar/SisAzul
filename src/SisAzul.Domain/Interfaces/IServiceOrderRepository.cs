using SisAzul.Domain.Entities;

namespace SisAzul.Domain.Interfaces;

public interface IServiceOrderRepository: IRepository<ServiceOrder>
{
    Task<ServiceOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(ServiceOrder order, CancellationToken cancellationToken = default);
    Task UpdateAsync(ServiceOrder order, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
