using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SisAzul.Application.DTOs;
using SisAzul.Application.DTOs.External;
using SisAzul.Application.Interfaces.External;
using SisAzul.Application.Models.External;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SisAzul.Infrastructure.External;

public class CrmServiceAdapter : ICrmServiceAdapter
{
    private readonly HttpClient _httpClient;
    private readonly CrmServiceSettings _settings;
    private readonly ILogger<CrmServiceAdapter> _logger;
    private readonly JsonSerializerOptions _jsonSerializerOptions;

    public CrmServiceAdapter(
        HttpClient httpClient,
        IOptions<CrmServiceSettings> settings,
        ILogger<CrmServiceAdapter> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;
        
        _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(_settings.TimeoutSeconds);
        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Basic",
                Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_settings.Username}:{_settings.Token}"))
            );

        _jsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = false
        };
    }

    public async Task SendCustomerToCrmAsync(CustomerDto customerDto)
    {
        try
        {
            _logger.LogInformation(
                "Enviando cliente {CustomerId} para o CRM",
                customerDto.Id);

            var crmCustomer = AdaptToCrmFormat(customerDto);

            var jsonContent = JsonSerializer.Serialize(crmCustomer, _jsonSerializerOptions);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            await SendWithRetryAsync(content);

            _logger.LogInformation(
                "Cliente {CustomerId} enviado com sucesso para o CRM",
                customerDto.Id);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex,
                "Erro de comunicação ao enviar cliente {CustomerId} para o CRM. Status: {StatusCode}",
                customerDto.Id, ex.StatusCode);
            throw new CrmIntegrationException(
                $"Falha na comunicação com o CRM: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Erro inesperado ao enviar cliente {CustomerId} para o CRM",
                customerDto.Id);
            throw new CrmIntegrationException(
                $"Erro inesperado na integração com CRM: {ex.Message}", ex);
        }
    }    

    private CrmCustomerDto AdaptToCrmFormat(CustomerDto customerDto)
    {
        return new CrmCustomerDto
        {
            Id = customerDto.Id,
            Name = customerDto.Name,
            Email = customerDto.Email,
            Phone = customerDto.Phone,
            IntegrationDate = DateTime.UtcNow
        };
    }

    private async Task SendWithRetryAsync(StringContent content)
    {
        var retryCount = 0;
        var maxRetries = _settings.MaxRetryAttempts;

        while (retryCount <= maxRetries)
        {
            try
            {
                var response = await _httpClient.PostAsync(
                    _settings.CustomerEndpoint,
                    content);

                response.EnsureSuccessStatusCode();
                return;
            }
            catch (HttpRequestException) when (retryCount < maxRetries)
            {
                retryCount++;
                var delay = TimeSpan.FromSeconds(Math.Pow(2, retryCount));
                _logger.LogWarning(
                    "Tentativa {RetryCount} falhou. Nova tentativa em {Delay} segundos",
                    retryCount, delay.TotalSeconds);

                await Task.Delay(delay);
            }
        }

        throw new HttpRequestException(
            $"Falha após {maxRetries} tentativas de envio para o CRM");
    }
}
