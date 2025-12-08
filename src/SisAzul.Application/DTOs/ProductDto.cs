namespace SisAzul.Application.DTOs;

public record ProductDto
{
    public Guid Id { get; set; } = Guid.Empty;
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required decimal Price { get; set; }
    public required string Image { get; set; }
    public required int Stock { get; set; } = 0;
    public required ProductCategoryDto ProductCategory { get; set; }


}
