using SisAzul.Application.DTOs;

namespace SisAzul.Application.Interfaces.External;

public interface ICrmServiceAdapter
{
    Task SendCustomerToCrmAsync(CustomerDto customerDto);    
}
