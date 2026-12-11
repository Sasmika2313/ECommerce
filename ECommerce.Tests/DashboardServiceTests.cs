
using ECommerce.Api.Data;
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.Tests;

public class DashboardServiceTests
{
    private static ECommerceDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ECommerceDbContext(options);
    }

    private static async Task SeedProductAsync(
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

        var inventory = new Inventory
        {
            ProductId = productId,
            Product = product,
            AvailableStock = stock,
            ReorderLevel = reorderLevel,
            LastUpdated = DateTime.UtcNow
        };

        context.Products.Add(product);
        context.Inventories.Add(inventory);

        await context.SaveChangesAsync();
    }

    private static User CreateUser(int userId, string role)
    {
        return new User
        {
            UserId = userId,
            Role = role
        };
    }

    [Fact]
    public async Task GetSummaryAsync_ReturnsCorrectDashboardSummary()
    {
        using var context = CreateContext();

        await SeedProductAsync(context, 1, "Keyboard", 3, 5);
        await SeedProductAsync(context, 2, "Mouse", 0, 5);
        await SeedProductAsync(context, 3, "Monitor", 20, 5);

        context.Users.AddRange(
            CreateUser(1, "Customer"),
            CreateUser(2, "Admin"));

        context.Orders.AddRange(
            new Order
            {
                OrderId = 1,
                UserId = 1,
                OrderDate = new DateTime(2026, 12, 1),
                TotalAmount = 500,
                OrderStatus = "Confirmed"
            },
            new Order
            {
                OrderId = 2,
                UserId = 1,
                OrderDate = new DateTime(2026, 12, 2),
                TotalAmount = 300,
                OrderStatus = "Pending"
            },
            new Order
            {
                OrderId = 3,
                UserId = 1,
                OrderDate = new DateTime(2026, 12, 3),
                TotalAmount = 200,
                OrderStatus = "Cancelled"
            });

        await context.SaveChangesAsync();

        var service = new DashboardService(context);

        var result = await service.GetSummaryAsync();

        Assert.Equal(800m, result.TotalSales);
        Assert.Equal(3, result.TotalOrders);
        Assert.Equal(3, result.TotalProducts);
        Assert.Equal(1, result.TotalCustomers);
        Assert.Equal(1, result.LowStockProducts);
        Assert.Equal(1, result.OutOfStockProducts);
    }

    [Fact]
    public async Task GetSummaryAsync_EmptyDatabase_ReturnsZeroValues()
    {
        using var context = CreateContext();

        var service = new DashboardService(context);

        var result = await service.GetSummaryAsync();

        Assert.Equal(0m, result.TotalSales);
        Assert.Equal(0, result.TotalOrders);
        Assert.Equal(0, result.TotalProducts);
        Assert.Equal(0, result.TotalCustomers);
        Assert.Equal(0, result.LowStockProducts);
        Assert.Equal(0, result.OutOfStockProducts);
    }

    [Fact]
    public async Task GetSalesStatisticsAsync_GroupsOrdersByDateAndIgnoresCancelled()
    {
        using var context = CreateContext();

        context.Users.Add(CreateUser(1, "Customer"));

        context.Orders.AddRange(
            new Order
            {
                OrderId = 1,
                UserId = 1,
                OrderDate = new DateTime(2026, 12, 1, 10, 0, 0),
                TotalAmount = 100,
                OrderStatus = "Confirmed"
            },
            new Order
            {
                OrderId = 2,
                UserId = 1,
                OrderDate = new DateTime(2026, 12, 1, 15, 0, 0),
                TotalAmount = 200,
                OrderStatus = "Pending"
            },
            new Order
            {
                OrderId = 3,
                UserId = 1,
                OrderDate = new DateTime(2026, 12, 2, 10, 0, 0),
                TotalAmount = 500,
                OrderStatus = "Cancelled"
            });

        await context.SaveChangesAsync();

        var service = new DashboardService(context);

        var result = await service.GetSalesStatisticsAsync(null, null);

        Assert.Equal(1, result.Count);
        Assert.Equal(new DateTime(2026, 12, 1), result[0].Date);
        Assert.Equal(300m, result[0].TotalSales);
        Assert.Equal(2, result[0].OrderCount);
    }

    [Fact]
    public async Task GetSalesStatisticsAsync_FiltersByDateRange()
    {
        using var context = CreateContext();

        context.Users.Add(CreateUser(1, "Customer"));

        context.Orders.AddRange(
            new Order
            {
                OrderId = 1,
                UserId = 1,
                OrderDate = new DateTime(2026, 12, 1),
                TotalAmount = 100,
                OrderStatus = "Confirmed"
            },
            new Order
            {
                OrderId = 2,
                UserId = 1,
                OrderDate = new DateTime(2026, 12, 5),
                TotalAmount = 200,
                OrderStatus = "Confirmed"
            },
            new Order
            {
                OrderId = 3,
                UserId = 1,
                OrderDate = new DateTime(2026, 12, 10),
                TotalAmount = 300,
                OrderStatus = "Confirmed"
            });

        await context.SaveChangesAsync();

        var service = new DashboardService(context);

        var result = await service.GetSalesStatisticsAsync(
            new DateTime(2026, 12, 4),
            new DateTime(2026, 12, 6));

        Assert.Single(result);
        Assert.Equal(new DateTime(2026, 12, 5), result[0].Date);
        Assert.Equal(200m, result[0].TotalSales);
    }

    [Fact]
    public async Task GetOrderStatusSummaryAsync_ReturnsGroupedStatuses()
    {
        using var context = CreateContext();

        context.Users.Add(CreateUser(1, "Customer"));

        context.Orders.AddRange(
            new Order
            {
                OrderId = 1,
                UserId = 1,
                OrderStatus = "Confirmed"
            },
            new Order
            {
                OrderId = 2,
                UserId = 1,
                OrderStatus = "Confirmed"
            },
            new Order
            {
                OrderId = 3,
                UserId = 1,
                OrderStatus = "Cancelled"
            });

        await context.SaveChangesAsync();

        var service = new DashboardService(context);

        var result = await service.GetOrderStatusSummaryAsync();

        Assert.Equal(2, result.Count);

        Assert.Equal("Cancelled", result[0].OrderStatus);
        Assert.Equal(1, result[0].Count);

        Assert.Equal("Confirmed", result[1].OrderStatus);
        Assert.Equal(2, result[1].Count);
    }

    [Fact]
    public async Task GetProductSalesAsync_ReturnsProductSalesAndIgnoresCancelledOrders()
    {
        using var context = CreateContext();

        await SeedProductAsync(context, 1, "Keyboard", 20, 5);
        await SeedProductAsync(context, 2, "Mouse", 20, 5);

        context.Users.Add(CreateUser(1, "Customer"));

        var keyboard = await context.Products.FindAsync(1);
        var mouse = await context.Products.FindAsync(2);

        var order1 = new Order
        {
            OrderId = 1,
            UserId = 1,
            OrderStatus = "Confirmed",
            TotalAmount = 400
        };

        var order2 = new Order
        {
            OrderId = 2,
            UserId = 1,
            OrderStatus = "Confirmed",
            TotalAmount = 200
        };

        var cancelledOrder = new Order
        {
            OrderId = 3,
            UserId = 1,
            OrderStatus = "Cancelled",
            TotalAmount = 500
        };

        context.Orders.AddRange(order1, order2, cancelledOrder);

        context.OrderItems.AddRange(
            new OrderItem
            {
                Order = order1,
                Product = keyboard!,
                ProductId = 1,
                Quantity = 2,
                UnitPrice = 100
            },
            new OrderItem
            {
                Order = order1,
                Product = mouse!,
                ProductId = 2,
                Quantity = 1,
                UnitPrice = 200
            },
            new OrderItem
            {
                Order = order2,
                Product = keyboard!,
                ProductId = 1,
                Quantity = 1,
                UnitPrice = 100
            },
            new OrderItem
            {
                Order = cancelledOrder,
                Product = mouse!,
                ProductId = 2,
                Quantity = 5,
                UnitPrice = 100
            });

        await context.SaveChangesAsync();

        var service = new DashboardService(context);

        var result = await service.GetProductSalesAsync();

        Assert.Equal(2, result.Count);

        var keyboardSales = result.Single(x => x.ProductId == 1);
        Assert.Equal(3, keyboardSales.QuantitySold);
        Assert.Equal(300m, keyboardSales.TotalSales);

        var mouseSales = result.Single(x => x.ProductId == 2);
        Assert.Equal(1, mouseSales.QuantitySold);
        Assert.Equal(200m, mouseSales.TotalSales);
    }
}
