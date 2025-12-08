using SisAzul.Domain.Interfaces;

namespace SisAzul.Domain.Entities;

public class Product: Entity, INullObject<Product>
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Image { get; init; } = string.Empty;
    public int Stock { get; init; }
    public ProductCategory ProductCategory { get; init; } = new();
    public int CategoryId { get; init; }
    public ICollection<ServiceLineItem?> ServiceLineItems { get; set; } = [];

    public static Product Empty()
    {
        return new Product();
    }
}
