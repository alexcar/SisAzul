using SisAzul.Domain.Entities;
using SisAzul.Domain.Interfaces;

namespace SisAzul.Infrastructure.Database.Repositories;

public class ServiceOfferingRepository : Repository<ServiceOffering>, IServiceOfferingRepository
{
    public ServiceOfferingRepository(SisAzulDbContext context) : base(context)
    {
    }
}
