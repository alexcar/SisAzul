using AutoMapper;
using SisAzul.Application.DTOs;
using SisAzul.Domain.Entities;

namespace SisAzul.Application.Mappings;

public class MappingProfile: Profile
{
    public MappingProfile()
    {
        CreateMap<Customer, CustomerDto>().ReverseMap();
        CreateMap<Employee, EmployeeDto>().ReverseMap();
        CreateMap<EmployeeType, EmployeeTypeDto>().ReverseMap();
        CreateMap<Product, ProductDto>().ReverseMap();
        CreateMap<ProductCategory, ProductCategoryDto>().ReverseMap();
        CreateMap<ServiceLineItem, ServiceLineItemDto>().ReverseMap();
        CreateMap<ServiceOffering, ServiceOfferingDto>().ReverseMap();
        CreateMap<ServiceOrder, ServiceOrderDto>().ReverseMap();
    }
}
