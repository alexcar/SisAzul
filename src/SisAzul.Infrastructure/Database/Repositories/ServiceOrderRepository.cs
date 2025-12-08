using SisAzul.Domain.Entities;
using SisAzul.Domain.Interfaces;

namespace SisAzul.Infrastructure.Database.Repositories;

public class ServiceOrderRepository : Repository<ServiceOrder>, IServiceOrderRepository
{
    public ServiceOrderRepository(SisAzulDbContext context) : base(context)
    {
    }

    public Task AddAsync(ServiceOrder order, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<ServiceOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(ServiceOrder order, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
