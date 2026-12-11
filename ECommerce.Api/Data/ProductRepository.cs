
using Microsoft.EntityFrameworkCore;
using ECommerce.Api.DTOs;
using ECommerce.Api.Models;

namespace ECommerce.Api.Data;

public class ProductRepository : IProductRepository
{
    private readonly ECommerceDbContext _context;

    public ProductRepository(ECommerceDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Inventory)
            .FirstOrDefaultAsync(p => p.ProductId == id);
    }

    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        return await _context.Categories
            .AnyAsync(c => c.CategoryId == categoryId);
    }

    public async Task AddAsync(Product product)
    {
        product.Inventory = new Inventory
        {
            AvailableStock = product.Stock,
            ReorderLevel = 5,
            LastUpdated = DateTime.UtcNow
        };

        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        if (product.Inventory == null)
        {
            product.Inventory = await _context.Inventories
                .FirstOrDefaultAsync(i => i.ProductId == product.ProductId);
        }

        if (product.Inventory == null)
        {
            product.Inventory = new Inventory
            {
                ProductId = product.ProductId,
                AvailableStock = product.Stock,
                ReorderLevel = 5,
                LastUpdated = DateTime.UtcNow
            };

            _context.Inventories.Add(product.Inventory);
        }
        else
        {
            product.Inventory.AvailableStock = product.Stock;
            product.Inventory.LastUpdated = DateTime.UtcNow;
        }

        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }

    public async Task<(List<Product> Products, int TotalCount)> SearchAsync(
        ProductSearchRequestDto request)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var keyword = request.Keyword.Trim().ToLower();

            query = query.Where(p =>
                p.ProductName.ToLower().Contains(keyword) ||
                p.Description.ToLower().Contains(keyword));
        }

        if (request.CategoryId.HasValue)
        {
            query = query.Where(p =>
                p.CategoryId == request.CategoryId.Value);
        }

        if (request.MinPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price >= request.MinPrice.Value);
        }

        if (request.MaxPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price <= request.MaxPrice.Value);
        }

        var totalCount = await query.CountAsync();

        query = request.SortBy.ToLowerInvariant() switch
        {
            "price" => request.SortOrder == "desc"
                ? query.OrderByDescending(p => p.Price)
                : query.OrderBy(p => p.Price),

            "productname" => request.SortOrder == "desc"
                ? query.OrderByDescending(p => p.ProductName)
                : query.OrderBy(p => p.ProductName),

            _ => query.OrderBy(p => p.ProductName)
        };

        var products = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return (products, totalCount);
    }
}
