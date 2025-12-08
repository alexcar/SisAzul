namespace SisAzul.Infrastructure.External;

public class CrmIntegrationException: Exception
{
    public CrmIntegrationException(string message) : base(message) { }
    public CrmIntegrationException(string message, Exception innerException)
        : base(message, innerException) { }
}
