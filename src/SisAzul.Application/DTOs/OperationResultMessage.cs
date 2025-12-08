namespace SisAzul.Application.DTOs;

public record class OperationResultMessage
{
    public OperationResultMessage()
    {

    }

    public OperationResultMessage(string message, OperationResultSeverity severity)
    {
        _ = message ?? throw new ArgumentNullException(nameof(message));
        Severity = severity;
    }

    public OperationResultMessage(string message, HttpStatusCodes statusCode)
    {
        Message = message ?? throw new ArgumentNullException(nameof(message));
        HttpStatusCode = statusCode;
    }

    public string Message { get; } = string.Empty;
    public OperationResultSeverity Severity { get; }
    public HttpStatusCodes HttpStatusCode { get; }
}

public enum OperationResultSeverity
{
    Information = 0,
    Warning = 1,
    Error = 2
}

public enum HttpStatusCodes
{
    OK = 200,
    Created = 201,
    Accepted = 202,
    NoContent = 204,
    Found = 302,
    BadRequest = 400,
    Unauthorized = 401,
    Forbidden = 403,
    NotFound = 404,
    MethodNotAllowed = 405,
    Conflict = 409,
    PreconditionFailed = 412,
    UnsupportedMediaType = 415,
    UnprocessableEntity = 422,
    InternalServerError = 500,
    NotImplemented = 501,
    BadGateway = 502,
    ServiceUnavailable = 503,
    GatewayTimeout = 504,
    HttpVersionNotSupported = 505,
    InsufficientStorage = 507,
    LoopDetected = 508,
    NetworkAuthenticationRequired = 511,
    NetworkConnectTimeoutError = 599,
}
