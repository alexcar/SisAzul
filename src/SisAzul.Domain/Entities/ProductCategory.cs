using SisAzul.Domain.Interfaces;

namespace SisAzul.Domain.Entities;

public class ProductCategory: Entity, INullObject<ProductCategory>
{
    public string Name { get; init; } = string.Empty;
    public ICollection<Product> Products { get; init; } = [];

    public static ProductCategory Empty()
    {
        return new ProductCategory();
    }

    public ProductCategory Update(string name)
    {
        return new ProductCategory
        {
            Name = name,
            Products = this.Products
        };
    }
}
