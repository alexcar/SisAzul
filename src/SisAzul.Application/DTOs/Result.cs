namespace SisAzul.Application.DTOs;

public record class Result
{
    public Result()
    {
        OperationResult = new OperationResultMessage();
    }

    public Result(OperationResultMessage operationResult)
    {
        OperationResult = operationResult;
    }

    // TODO: Ver a possibilidade de substituir o object por um tipo genérico
    public object? Data { get; init; } = default!;
    public bool Succeeded => !HasErrors();
    // public IReadOnlyCollection<string> Errors { get; init; }
    public OperationResultMessage OperationResult { get; init; }

    public bool HasErrors()
    {
        return OperationResult.HttpStatusCode == HttpStatusCodes.NotFound ||
               OperationResult.HttpStatusCode == HttpStatusCodes.BadRequest ||
               OperationResult.HttpStatusCode == HttpStatusCodes.InternalServerError;
    }

    public static Result WithData<T>(T data)
    {
        return new Result
        {
            Data = data,
            OperationResult = new OperationResultMessage()
        };
    }

    //public Result1 AddError(params string[] errors)
    //{
    //    return new Result1
    //    {
    //        Errors = errors.ToImmutableList()
    //    };
    //}

    //private IEnumerable<OperationResultMessage> FindErrors()
    //    => Messages.Where(x =>
    //        x.Severity == OperationResultSeverity.Error ||
    //        x.StatusCode == HttpStatusCodes.NotFound ||
    //        x.StatusCode == HttpStatusCodes.BadRequest ||
    //        x.StatusCode == HttpStatusCodes.InternalServerError);
}
