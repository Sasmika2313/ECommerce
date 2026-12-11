
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Inventory;
using Microsoft.EntityFrameworkCore;
using ECommerce.Api.Models;

namespace ECommerce.Api.Services;

public class InventoryService
{
    private readonly ECommerceDbContext _context;

    public InventoryService(ECommerceDbContext context)
    {
        _context = context;
    }

    public async Task<List<InventoryResponseDto>> GetAllAsync()
    {
        var inventories = await _context.Inventories
            .AsNoTracking()
            .Include(i => i.Product)
            .OrderBy(i => i.Product.ProductName)
            .ToListAsync();

        return inventories.Select(MapToDto).ToList();
    }

    public async Task<InventoryResponseDto?> GetByProductIdAsync(int productId)
    {
        var inventory = await _context.Inventories
            .AsNoTracking()
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.ProductId == productId);

        return inventory == null ? null : MapToDto(inventory);
    }

    public async Task<List<InventoryResponseDto>> GetLowStockAsync()
    {
        var inventories = await _context.Inventories
            .AsNoTracking()
            .Include(i => i.Product)
            .Where(i => i.AvailableStock > 0 &&
                        i.AvailableStock <= i.ReorderLevel)
            .OrderBy(i => i.AvailableStock)
            .ToListAsync();

        return inventories.Select(MapToDto).ToList();
    }

    public async Task<List<InventoryResponseDto>> GetOutOfStockAsync()
    {
        var inventories = await _context.Inventories
            .AsNoTracking()
            .Include(i => i.Product)
            .Where(i => i.AvailableStock == 0)
            .OrderBy(i => i.Product.ProductName)
            .ToListAsync();

        return inventories.Select(MapToDto).ToList();
    }

    public async Task<InventoryResponseDto> AdjustStockAsync(
        int productId,
        StockAdjustmentDto request)
    {
        if (request.Quantity == 0)
        {
            throw new ArgumentException(
                "Adjustment quantity cannot be zero.");
        }

        if (string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new ArgumentException(
                "Please provide a reason for the stock adjustment.");
        }

        var inventory = await _context.Inventories
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.ProductId == productId);

        if (inventory == null)
            throw new KeyNotFoundException("Inventory record not found.");

        var newStock = (long)inventory.AvailableStock + request.Quantity;

        if (newStock < 0)
        {
            throw new ArgumentException(
                $"Insufficient stock. Available stock: {inventory.AvailableStock}.");
        }

        if (newStock > int.MaxValue)
        {
            throw new ArgumentException("Stock value is too large.");
        }

        inventory.AvailableStock = (int)newStock;
        inventory.Product.Stock = inventory.AvailableStock;
        inventory.LastUpdated = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(inventory);
    }

    public async Task<InventoryResponseDto?> UpdateReorderLevelAsync(
        int productId,
        UpdateReorderLevelDto request)
    {
        if (request.ReorderLevel < 0)
        {
            throw new ArgumentException(
                "Reorder level cannot be negative.");
        }

        var inventory = await _context.Inventories
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.ProductId == productId);

        if (inventory == null)
            return null;

        inventory.ReorderLevel = request.ReorderLevel;
        inventory.LastUpdated = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(inventory);
    }

    private static InventoryResponseDto MapToDto(Inventory inventory)
    {
        return new InventoryResponseDto
        {
            InventoryId = inventory.InventoryId,
            ProductId = inventory.ProductId,
            ProductName = inventory.Product.ProductName,
            AvailableStock = inventory.AvailableStock,
            ReorderLevel = inventory.ReorderLevel,
            LastUpdated = inventory.LastUpdated
        };
    }
}
