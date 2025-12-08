using SisAzul.Domain.Entities;
using SisAzul.Domain.Interfaces;

namespace SisAzul.Infrastructure.Database.Repositories;

public class ServiceLineItemRepository : Repository<ServiceLineItem>, IServiceLineItemRepository
{
    public ServiceLineItemRepository(SisAzulDbContext context) : base(context)
    {
    }
}
