using AutoMapper;
using SisAzul.Application.DTOs;
using SisAzul.Domain.Entities;

namespace SisAzul.Application.Services;

public class CustomerMapper : ICustomerMapper
{
    private readonly IMapper _mapper;
    public CustomerMapper(IMapper mapper) => _mapper = mapper;

    public Customer MapToDomain(CustomerDto dto)
    {
        return _mapper.Map<Customer>(dto);
    }

    public CustomerDto MapToDto(Customer customer)
    {
        return _mapper.Map<CustomerDto>(customer);
    }

    public void MapToExisting(CustomerDto dto, Customer existing)
    {
        _mapper.Map(dto, existing);
    }
}
