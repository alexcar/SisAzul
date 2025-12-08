using SisAzul.Domain.Entities;
using SisAzul.Domain.Interfaces;

namespace SisAzul.Infrastructure.Database.Repositories;

public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(SisAzulDbContext context) : base(context)
    {
    }
}
