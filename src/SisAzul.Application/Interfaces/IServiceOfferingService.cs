using SisAzul.Application.DTOs;

namespace SisAzul.Application.Interfaces;

public interface IServiceOfferingService
{
    Task<Result> GetServiceOfferingAsync();
    Task<Result> GetServiceOfferingByIdAsync(Guid id);
    Task<Result> CreateServiceOfferingAsync(ServiceOfferingDto serviceOfferingDto);
    Task<Result> UpdateServiceOfferingAsync(Guid id, ServiceOfferingDto serviceOfferingDto);
    Task<Result> DeleteServiceOfferingAsync(Guid id);
}
