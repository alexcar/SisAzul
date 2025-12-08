namespace SisAzul.Application.DTOs;

public record ProductCategoryDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
}
