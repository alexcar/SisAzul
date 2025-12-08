using SisAzul.Application.DTOs;
using SisAzul.Application.Interfaces;
using SisAzul.Application.Interfaces.External;
using SisAzul.Domain.Interfaces;

namespace SisAzul.Application.Services;

public class CustomerService(
    IUnitOfWork unitOfWork, 
    ICustomerValidator validator, 
    ICustomerMapper customerMapper,
    ICrmServiceAdapter _crmServiceAdapter) : ICustomerService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ICustomerValidator _validator = validator;
    private readonly ICustomerMapper _customerMapper = customerMapper;
    private readonly ICrmServiceAdapter _crmServiceAdapter = _crmServiceAdapter;

    public async Task<IEnumerable<CustomerDto>> GetCustomersAsync()
    {
        var customers = await _unitOfWork.Customers.GetAllAsync();

        var customersDto = customers.Select(c => _customerMapper.MapToDto(c));

        return customersDto;
    }

    public async Task<CustomerDto?> GetCustomerByIdAsync(Guid id)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(id);
        
        if (customer is null)
            return null;

        var customerDto = _customerMapper.MapToDto(customer);

        return customerDto;
    }

    public async Task<CustomerDto> CreateCustomerAsync(CustomerDto customerDto)
    {
        var validation = await _validator.ValidateForCreateAsync(customerDto);
        
        if (validation is not null) 
            throw new InvalidOperationException(validation.ToString());

        var customer = _customerMapper.MapToDomain(customerDto);
        customer.Create();

        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveAsync();        

        await SendCreateOrUpdateCustomerToCrmAsync(customerDto);

        return _customerMapper.MapToDto(customer);
    }

    public async Task UpdateCustomerAsync(Guid id, CustomerDto customerDto)
    {
        var validation = await _validator.ValidateForUpdateAsync(id, customerDto);
        
        if (validation is not null) 
            throw new InvalidOperationException(validation.ToString());

        var existingCustomer = await _unitOfWork.Customers.GetByIdAsync(id);
        
        if (existingCustomer is null) 
            throw new InvalidOperationException($"Cliente com {id} não encontrado");

        _customerMapper.MapToExisting(customerDto, existingCustomer);
        existingCustomer.Update(existingCustomer);

        await _unitOfWork.Customers.UpdateAsync(existingCustomer);
        await _unitOfWork.SaveAsync();        

        await SendCreateOrUpdateCustomerToCrmAsync(customerDto);
    }    

    private async Task SendCreateOrUpdateCustomerToCrmAsync(CustomerDto customerDto)
    {
        _ = Task.Run(async () =>
        {
            try
            {
                await _crmServiceAdapter.SendCustomerToCrmAsync(customerDto);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Falha ao enviar cliente {CustomerId} para o CRM. " +
                    "O cliente foi salvo localmente.", ex);
            }
        });
    }

    public async Task DeleteCustomerAsync(Guid id)
    {
        var existingCustomer = await _unitOfWork.Customers.GetByIdAsync(id);
        
        if (existingCustomer is null)
            throw new InvalidOperationException($"Cliente com {id} não encontrado");

        await _unitOfWork.Customers.DeleteAsync(existingCustomer);
        await _unitOfWork.SaveAsync();        
    }                   
}
