using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SisAzul.Application.Interfaces;
using SisAzul.Application.Mappings;
using SisAzul.Application.Services;
using SisAzul.Domain.Interfaces;
using SisAzul.Infrastructure.Database;
using SisAzul.Infrastructure.Database.Repositories;
using SisAzul.Infrastructure.Singletons;

namespace SisAzul.Infrastructure.IoC;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        // Register infrastructure services here
        services.AddDbContext<SisAzulDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));        

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICustomerService, CustomerService>();

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IEmployeeService, EmployeeService>();

        services.AddScoped<IEmployeeTypeRepository, EmployeeTypeRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();
        services.AddScoped<IEmployeeTypeRepository, EmployeeTypeRepository>();
        services.AddScoped<IServiceLineItemRepository, ServiceLineItemRepository>();
        services.AddScoped<IServiceOfferingRepository, ServiceOfferingRepository>();
        services.AddScoped<IServiceOrderRepository, ServiceOrderRepository>();

        services.AddScoped<ICustomerValidator, CustomerValidator>();
        services.AddScoped<ICustomerMapper, CustomerMapper>();

        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());        
        
        services.AddSingleton<LoggerSingleton>();        

        return services;
    }
}
