using SisAzul.Application.DTOs;
using SisAzul.Domain.Entities;

namespace SisAzul.Application.Services;

public interface ICustomerMapper
{
    Customer MapToDomain(CustomerDto dto);
    CustomerDto MapToDto(Customer customer);
    void MapToExisting(CustomerDto dto, Customer existing);
}
