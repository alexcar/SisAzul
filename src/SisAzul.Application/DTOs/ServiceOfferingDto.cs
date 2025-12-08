namespace SisAzul.Application.DTOs;

public record ServiceOfferingDto
{
    public Guid Id { get; set; } = Guid.Empty;
    public required string Name { get; set; }
}
