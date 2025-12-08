using SisAzul.Domain.Entities;
using SisAzul.Domain.Interfaces;

namespace SisAzul.Infrastructure.Database.Repositories;

public class EmployeeTypeRepository : Repository<EmployeeType>, IEmployeeTypeRepository
{
    public EmployeeTypeRepository(SisAzulDbContext context) : base(context)
    {
    }
}
