using SisAzul.Application.DTOs;

namespace SisAzul.Application.Services;

public interface ICustomerValidator
{
    Task<Result?> ValidateForCreateAsync(CustomerDto dto);
    Task<Result?> ValidateForUpdateAsync(Guid id, CustomerDto dto);
    Task<Result?> ValidateForDeleteAsync(Guid id);
}
