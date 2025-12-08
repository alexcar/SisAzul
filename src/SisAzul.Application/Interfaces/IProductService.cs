using SisAzul.Application.DTOs;

namespace SisAzul.Application.Interfaces;

public interface IProductService
{
    Task<Result> GetProductsAsync();
    Task<Result> GetProductByIdAsync(Guid id);
    Task<Result> CreateProductAsync(ProductDto productDto);
    Task<Result> UpdateProductAsync(Guid id, ProductDto productDto);
    Task<Result> DeleteProductAsync(Guid id);
}
