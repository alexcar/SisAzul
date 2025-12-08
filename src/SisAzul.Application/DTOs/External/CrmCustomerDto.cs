using System.Text.Json.Serialization;

namespace SisAzul.Application.DTOs.External;

public class CrmCustomerDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("nome")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("telefone")]
    public string Phone { get; set; } = string.Empty;

    [JsonPropertyName("sistema_origem")]
    public string SourceSystem { get; } = "SISAZUL";

    [JsonPropertyName("data_integracao")]
    public DateTime IntegrationDate { get; set; }
}
