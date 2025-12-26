using MySqlDemo.DTOs;

namespace MySqlDemo.Services.Interfaces;

public interface IProductService
{
    Task<List<ProductResponseDto>> GetAllProductsAsync();
    Task<ProductResponseDto?> GetProductByIdAsync(int id);
    Task<List<ProductResponseDto>> SearchProductsAsync(string searchTerm);
    Task<List<ProductResponseDto>> GetProductsByCategoryAsync(string category);
    Task<ProductResponseDto> CreateProductAsync(ProductCreateDto dto);
    Task<ProductResponseDto?> UpdateProductAsync(int id, ProductUpdateDto dto);
    Task<bool> DeleteProductAsync(int id);
}
