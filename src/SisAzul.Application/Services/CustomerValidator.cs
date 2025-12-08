using SisAzul.Application.DTOs;

namespace SisAzul.Application.Services;

public class CustomerValidator : ICustomerValidator
{
    public Task<Result?> ValidateForCreateAsync(CustomerDto dto)
    {
        // Implementar regras (ex.: campos obrigatórios, formato, consistência)
        if (dto == null) 
            return Task.FromResult<Result?>(new Result(new OperationResultMessage("Body is required", HttpStatusCodes.BadRequest)));
        
        // outras validações...
        return Task.FromResult<Result?>(null);
    }

    public Task<Result?> ValidateForUpdateAsync(Guid id, CustomerDto dto)
    {
        if (dto == null || dto.Id == Guid.Empty || id != dto.Id)
            return Task.FromResult<Result?>(new Result(new OperationResultMessage("Invalid request", HttpStatusCodes.BadRequest)));

        return Task.FromResult<Result?>(null);
    }

    public Task<Result?> ValidateForDeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return Task.FromResult<Result?>(new Result(new OperationResultMessage("Invalid id", HttpStatusCodes.BadRequest)));

        return Task.FromResult<Result?>(null);
    }    
}
