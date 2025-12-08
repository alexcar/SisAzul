using SisAzul.Application.DTOs;

namespace SisAzul.Application.Interfaces;

public interface IServiceLineItemService
{
    Task<Result> GetServiceLineItensAsync();
    Task<Result> GetServiceLineItemByIdAsync(Guid id);
    Task<Result> CreateServiceLineItemAsync(ServiceLineItemDto serviceLineItemDto);
    Task<Result> UpdateServiceLineItemAsync(Guid id, ServiceLineItemDto serviceLineItemDto);
    Task<Result> DeleteServiceLineItemAsync(Guid id);
}
