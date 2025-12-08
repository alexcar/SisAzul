namespace SisAzul.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICustomerRepository Customers { get; }
    IEmployeeRepository Employees { get; }
    IEmployeeTypeRepository EmployeeTypes { get; }
    IProductRepository Products { get; }
    IProductCategoryRepository ProductCategories { get; }
    IServiceLineItemRepository ServiceLineItens { get; }
    IServiceOfferingRepository ServiceOfferings { get; }
    IServiceOrderRepository ServiceOrders { get; }
    Task<int> SaveAsync();
}
