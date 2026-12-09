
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
        return products.Select(MapToDto).ToList();
    }

    public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        return product == null ? null : MapToDto(product);
    }

    public async Task<PagedResponseDto<ProductResponseDto>> SearchProductsAsync(
        ProductSearchRequestDto request)
    {
        if (request.PageNumber < 1)
            throw new ArgumentException("Page number must be at least 1.");

        if (request.PageSize < 1 || request.PageSize > 100)
            throw new ArgumentException("Page size must be between 1 and 100.");

        if (request.CategoryId.HasValue && request.CategoryId <= 0)
            throw new ArgumentException("Invalid category ID.");

        if (request.MinPrice < 0 || request.MaxPrice < 0)
            throw new ArgumentException("Price cannot be negative.");

        if (request.MinPrice.HasValue &&
            request.MaxPrice.HasValue &&
            request.MinPrice > request.MaxPrice)
        {
            throw new ArgumentException(
                "Minimum price cannot exceed maximum price.");
        }

        if (!new[] { "price", "productname" }
            .Contains(request.SortBy.ToLowerInvariant()))
        {
            throw new ArgumentException(
                "Sort by must be price or productName.");
        }

        if (!new[] { "asc", "desc" }
            .Contains(request.SortOrder.ToLowerInvariant()))
        {
            throw new ArgumentException(
                "Sort order must be asc or desc.");
        }

        request.SortBy = request.SortBy.ToLowerInvariant();
        request.SortOrder = request.SortOrder.ToLowerInvariant();

        var result = await _repository.SearchAsync(request);

        return new PagedResponseDto<ProductResponseDto>
        {
            Items = result.Products.Select(MapToDto).ToList(),
            TotalCount = result.TotalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public async Task<ProductResponseDto> CreateProductAsync(
        ProductCreateDto dto)
    {
        ValidateProduct(
            dto.ProductName, dto.Description, dto.Price, dto.Stock);

        if (!await _repository.CategoryExistsAsync(dto.CategoryId))
            throw new ArgumentException("Invalid category ID.");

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
        int id, ProductUpdateDto dto)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return null;

        ValidateProduct(
            dto.ProductName, dto.Description, dto.Price, dto.Stock);

        if (!await _repository.CategoryExistsAsync(dto.CategoryId))
            throw new ArgumentException("Invalid category ID.");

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
            return false;

        await _repository.DeleteAsync(product);
        return true;
    }

    private static void ValidateProduct(
        string name, string description, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be empty.");

        if (name.Trim().Length > 150)
            throw new ArgumentException(
                "Product name cannot exceed 150 characters.");

        if (description == null || description.Trim().Length > 1000)
            throw new ArgumentException(
                "Description cannot exceed 1000 characters.");

        if (price <= 0)
            throw new ArgumentException("Price must be greater than zero.");

        if (stock < 0)
            throw new ArgumentException("Stock cannot be negative.");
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
