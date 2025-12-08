namespace SisAzul.Application.DTOs;

public record ServiceLineItemDto
{
    public Guid Id { get; set; } = Guid.Empty; 
    public required string Name { get; set; }
    public required string Description { get; set; }

}
