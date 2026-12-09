
using ECommerce.Api.DTOs;
using ECommerce.Api.Models;

namespace ECommerce.Api.Data;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task<bool> CategoryExistsAsync(int categoryId);

    Task AddAsync(Product product);

    Task UpdateAsync(Product product);

    Task DeleteAsync(Product product);

    Task<(List<Product> Products, int TotalCount)> SearchAsync(
        ProductSearchRequestDto request);
}
