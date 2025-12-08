using SisAzul.Domain.Interfaces;

namespace SisAzul.Infrastructure.Database.Repositories;

public class UnitOfWork(SisAzulDbContext context,
    ICustomerRepository customerRepository,
    IEmployeeRepository employeeRepository,
    IEmployeeTypeRepository employeeTypeRepository,
    IProductRepository productRepository,
    IProductCategoryRepository productCategoryRepository,
    IServiceLineItemRepository serviceLineItemRepository,
    IServiceOfferingRepository serviceOfferingRepository,
    IServiceOrderRepository serviceOrderRepository) : IUnitOfWork
{
    private readonly SisAzulDbContext _context = context;

    public ICustomerRepository Customers { get; } = customerRepository;

    public IEmployeeRepository Employees { get; } = employeeRepository;

    public IEmployeeTypeRepository EmployeeTypes { get; } = employeeTypeRepository;

    public IProductRepository Products { get; } = productRepository;

    public IProductCategoryRepository ProductCategories { get; } = productCategoryRepository;

    public IServiceLineItemRepository ServiceLineItens { get; } = serviceLineItemRepository;

    public IServiceOfferingRepository ServiceOfferings { get; } = serviceOfferingRepository;

    public IServiceOrderRepository ServiceOrders { get; } = serviceOrderRepository;

    public async Task<int> SaveAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }    

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _context.Dispose();
        }
    }
}
