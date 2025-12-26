using MySqlDemo.DTOs;
using MySqlDemo.Models;
using MySqlDemo.Repositories.Interfaces;
using MySqlDemo.Services.Interfaces;

namespace MySqlDemo.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ProductResponseDto>> GetAllProductsAsync()
    {
        var products = await _repository.GetAllAsync();
        return products.Select(MapToDto).ToList();
    }

    public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        return product == null ? null : MapToDto(product);
    }

    public async Task<List<ProductResponseDto>> SearchProductsAsync(string searchTerm)
    {
        var products = await _repository.SearchAsync(searchTerm);
        return products.Select(MapToDto).ToList();
    }

    public async Task<List<ProductResponseDto>> GetProductsByCategoryAsync(string category)
    {
        var products = await _repository.GetByCategoryAsync(category);
        return products.Select(MapToDto).ToList();
    }

    public async Task<ProductResponseDto> CreateProductAsync(ProductCreateDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            Category = dto.Category,
            ImageUrl = dto.ImageUrl,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        var savedProduct = await _repository.AddAsync(product);
        return MapToDto(savedProduct);
    }

    public async Task<ProductResponseDto?> UpdateProductAsync(int id, ProductUpdateDto dto)
    {
        var product = new Product
        {
            Id = id,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            Category = dto.Category,
            ImageUrl = dto.ImageUrl
        };

        var updatedProduct = await _repository.UpdateAsync(product);
        return updatedProduct == null ? null : MapToDto(updatedProduct);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    private static ProductResponseDto MapToDto(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Category = product.Category,
            ImageUrl = product.ImageUrl,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}
