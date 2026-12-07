
using ECommerce.Api.Data;
using ECommerce.Api.DTOs;
using ECommerce.Api.Models;

namespace ECommerce.Api.Services;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ProductResponseDto>> GetAllProductsAsync()
    {
        var products = await _repository.GetAllAsync();

        return products.Select(p => MapToDto(p)).ToList();
    }

    public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        return product == null ? null : MapToDto(product);
    }

    public async Task<ProductResponseDto> CreateProductAsync(
        ProductCreateDto dto)
    {
        ValidateProduct(
            dto.ProductName,
            dto.Description,
            dto.Price,
            dto.Stock);

        if (!await _repository.CategoryExistsAsync(dto.CategoryId))
        {
            throw new ArgumentException("Invalid category ID.");
        }

        var product = new Product
        {
            ProductName = dto.ProductName.Trim(),
            Description = dto.Description.Trim(),
            Price = dto.Price,
            Stock = dto.Stock,
            CategoryId = dto.CategoryId,
            IsActive = true
        };

        await _repository.AddAsync(product);

        var savedProduct = await _repository.GetByIdAsync(product.ProductId);

        return MapToDto(savedProduct!);
    }

    public async Task<ProductResponseDto?> UpdateProductAsync(
        int id,
        ProductUpdateDto dto)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
        {
            return null;
        }

        ValidateProduct(
            dto.ProductName,
            dto.Description,
            dto.Price,
            dto.Stock);

        if (!await _repository.CategoryExistsAsync(dto.CategoryId))
        {
            throw new ArgumentException("Invalid category ID.");
        }

        product.ProductName = dto.ProductName.Trim();
        product.Description = dto.Description.Trim();
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.CategoryId = dto.CategoryId;
        product.IsActive = dto.IsActive;

        await _repository.UpdateAsync(product);

        var updatedProduct = await _repository.GetByIdAsync(id);

        return MapToDto(updatedProduct!);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
        {
            return false;
        }

        await _repository.DeleteAsync(product);

        return true;
    }

    private static void ValidateProduct(
        string name,
        string description,
        decimal price,
        int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name cannot be empty.");
        }

        if (name.Trim().Length > 150)
        {
            throw new ArgumentException(
                "Product name cannot exceed 150 characters.");
        }

        if (description == null || description.Trim().Length > 1000)
        {
            throw new ArgumentException(
                "Description cannot exceed 1000 characters.");
        }

        if (price <= 0)
        {
            throw new ArgumentException("Price must be greater than zero.");
        }

        if (stock < 0)
        {
            throw new ArgumentException("Stock cannot be negative.");
        }

        if (stock < 0)
        {
            throw new ArgumentException("Stock cannot be negative.");
        }
    }

    private static ProductResponseDto MapToDto(Product product)
    {
        return new ProductResponseDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            IsActive = product.IsActive,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.CategoryName
        };
    }
}
