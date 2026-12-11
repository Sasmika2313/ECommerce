using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Microsoft.EntityFrameworkCore;

public class InventoryServiceTests
{
    private static ECommerceDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ECommerceDbContext(options);
    }

    private static async Task SeedInventoryAsync(
        ECommerceDbContext context,
        int productId,
        string productName,
        int stock,
        int reorderLevel)
    {
        var category = new Category
        {
            CategoryName = $"Category {productId}",
            Description = "Test category"
        };

        var product = new Product
        {
            ProductId = productId,
            ProductName = productName,
            Description = "Test product",
            Price = 100,
            Stock = stock,
            IsActive = true,
            Category = category
        };

        context.Products.Add(product);

        context.Inventories.Add(new Inventory
        {
            ProductId = productId,
            Product = product,
            AvailableStock = stock,
            ReorderLevel = reorderLevel,
            LastUpdated = DateTime.UtcNow
        });

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllInventoryItems()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context, 1, "Keyboard", 20, 5);
        await SeedInventoryAsync(context, 2, "Mouse", 10, 3);

        var service = new InventoryService(context);

        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Keyboard", result[0].ProductName);
        Assert.Equal("Mouse", result[1].ProductName);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnItemsInProductNameOrder()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context, 1, "Mouse", 10, 3);
        await SeedInventoryAsync(context, 2, "Keyboard", 20, 5);

        var service = new InventoryService(context);

        var result = await service.GetAllAsync();

        Assert.Equal("Keyboard", result[0].ProductName);
        Assert.Equal("Mouse", result[1].ProductName);
    }

    [Fact]
    public async Task GetByProductIdAsync_ShouldReturnInventory()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context, 1, "Keyboard", 20, 5);

        var service = new InventoryService(context);

        var result = await service.GetByProductIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.ProductId);
        Assert.Equal("Keyboard", result.ProductName);
        Assert.Equal(20, result.AvailableStock);
    }

    [Fact]
    public async Task GetByProductIdAsync_ShouldReturnNullWhenNotFound()
    {
        using var context = CreateContext();

        var service = new InventoryService(context);

        var result = await service.GetByProductIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetLowStockAsync_ShouldReturnOnlyLowStockItems()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context, 1, "Keyboard", 3, 5);
        await SeedInventoryAsync(context, 2, "Mouse", 20, 5);
        await SeedInventoryAsync(context, 3, "Monitor", 0, 5);

        var service = new InventoryService(context);

        var result = await service.GetLowStockAsync();

        Assert.Single(result);
        Assert.Equal("Keyboard", result[0].ProductName);
        Assert.Equal(3, result[0].AvailableStock);
    }

    [Fact]
    public async Task GetOutOfStockAsync_ShouldReturnOnlyZeroStockItems()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context, 1, "Keyboard", 0, 5);
        await SeedInventoryAsync(context, 2, "Mouse", 10, 5);
        await SeedInventoryAsync(context, 3, "Monitor", 0, 5);

        var service = new InventoryService(context);

        var result = await service.GetOutOfStockAsync();

        Assert.Equal(2, result.Count);
        Assert.All(result, item =>
            Assert.Equal(0, item.AvailableStock));
    }

    [Fact]
    public async Task AdjustStockAsync_ShouldIncreaseStock()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context, 1, "Keyboard", 10, 5);

        var service = new InventoryService(context);

        var result = await service.AdjustStockAsync(
            1,
            new StockAdjustmentDto
            {
                Quantity = 5,
                Reason = "New stock received"
            });

        Assert.Equal(15, result.AvailableStock);

        var product = await context.Products.FindAsync(1);
        Assert.NotNull(product);
        Assert.Equal(15, product.Stock);
    }

    [Fact]
    public async Task AdjustStockAsync_ShouldDecreaseStock()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context, 1, "Keyboard", 10, 5);

        var service = new InventoryService(context);

        var result = await service.AdjustStockAsync(
            1,
            new StockAdjustmentDto
            {
                Quantity = -3,
                Reason = "Damaged stock"
            });

        Assert.Equal(7, result.AvailableStock);

        var product = await context.Products.FindAsync(1);
        Assert.NotNull(product);
        Assert.Equal(7, product.Stock);
    }

    [Fact]
    public async Task AdjustStockAsync_ShouldRejectZeroQuantity()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context, 1, "Keyboard", 10, 5);

        var service = new InventoryService(context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AdjustStockAsync(
                1,
                new StockAdjustmentDto
                {
                    Quantity = 0,
                    Reason = "Test"
                }));
    }

    [Fact]
    public async Task AdjustStockAsync_ShouldRejectEmptyReason()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context, 1, "Keyboard", 10, 5);

        var service = new InventoryService(context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AdjustStockAsync(
                1,
                new StockAdjustmentDto
                {
                    Quantity = 2,
                    Reason = " "
                }));
    }

    [Fact]
    public async Task AdjustStockAsync_ShouldRejectNegativeResultingStock()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context, 1, "Keyboard", 5, 2);

        var service = new InventoryService(context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AdjustStockAsync(
                1,
                new StockAdjustmentDto
                {
                    Quantity = -10,
                    Reason = "Stock correction"
                }));

        var inventory = await context.Inventories
            .FirstAsync(i => i.ProductId == 1);

        Assert.Equal(5, inventory.AvailableStock);
    }

    [Fact]
    public async Task AdjustStockAsync_ShouldThrowWhenInventoryDoesNotExist()
    {
        using var context = CreateContext();

        var service = new InventoryService(context);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            service.AdjustStockAsync(
                99,
                new StockAdjustmentDto
                {
                    Quantity = 5,
                    Reason = "New stock"
                }));
    }

    [Fact]
    public async Task UpdateReorderLevelAsync_ShouldUpdateReorderLevel()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context, 1, "Keyboard", 10, 5);

        var service = new InventoryService(context);

        var result = await service.UpdateReorderLevelAsync(
            1,
            new UpdateReorderLevelDto
            {
                ReorderLevel = 8
            });

        Assert.NotNull(result);
        Assert.Equal(8, result.ReorderLevel);
    }

    [Fact]
    public async Task UpdateReorderLevelAsync_ShouldRejectNegativeLevel()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context, 1, "Keyboard", 10, 5);

        var service = new InventoryService(context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.UpdateReorderLevelAsync(
                1,
                new UpdateReorderLevelDto
                {
                    ReorderLevel = -1
                }));
    }

    [Fact]
    public async Task UpdateReorderLevelAsync_ShouldReturnNullWhenNotFound()
    {
        using var context = CreateContext();

        var service = new InventoryService(context);

        var result = await service.UpdateReorderLevelAsync(
            99,
            new UpdateReorderLevelDto
            {
                ReorderLevel = 5
            });

        Assert.Null(result);
    }
}