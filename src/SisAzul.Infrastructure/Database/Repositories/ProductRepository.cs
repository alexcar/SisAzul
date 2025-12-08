using SisAzul.Domain.Entities;
using SisAzul.Domain.Interfaces;

namespace SisAzul.Infrastructure.Database.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(SisAzulDbContext context) : base(context)
    {
    }
}
