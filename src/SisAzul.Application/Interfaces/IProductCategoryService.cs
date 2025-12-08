using SisAzul.Application.DTOs;

namespace SisAzul.Application.Interfaces;

public interface IProductCategoryService
{
    Task<Result> GetProductCategoriesAsync();
    Task<Result> GetProductCategoryByIdAsync(Guid id);
    Task<Result> CreateProductCategoryAsync(ProductCategoryDto productCategoryDto);
    Task<Result> UpdateProductCategoryAsync(Guid id, ProductCategoryDto productCategoryDto);
    Task<Result> DeleteProductCategoryAsync(Guid id);
}
