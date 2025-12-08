using SisAzul.Application.DTOs;

namespace SisAzul.Application.Interfaces;

public interface ICustomerService
{
    Task<IEnumerable<CustomerDto>> GetCustomersAsync();
    Task<CustomerDto?> GetCustomerByIdAsync(Guid id);
    Task<CustomerDto> CreateCustomerAsync(CustomerDto customerDto);
    Task UpdateCustomerAsync(Guid id, CustomerDto customerDto);
    Task DeleteCustomerAsync(Guid id);    
}
