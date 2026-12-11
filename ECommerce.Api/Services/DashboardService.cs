
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Services;

public class DashboardService
{
    private readonly ECommerceDbContext _context;

    public DashboardService(ECommerceDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        var totalSales = await _context.Orders
            .Where(o => o.OrderStatus != "Cancelled")
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

        var totalOrders = await _context.Orders.CountAsync();

        var totalProducts = await _context.Products.CountAsync();

        var totalCustomers = await _context.Users
            .CountAsync(u => u.Role == "Customer");

        var lowStockProducts = await _context.Inventories
            .CountAsync(i =>
                i.AvailableStock > 0 &&
                i.AvailableStock <= i.ReorderLevel);

        var outOfStockProducts = await _context.Inventories
            .CountAsync(i => i.AvailableStock == 0);

        return new DashboardSummaryDto
        {
            TotalSales = totalSales,
            TotalOrders = totalOrders,
            TotalProducts = totalProducts,
            TotalCustomers = totalCustomers,
            LowStockProducts = lowStockProducts,
            OutOfStockProducts = outOfStockProducts
        };
    }

    public async Task<List<SalesStatisticDto>> GetSalesStatisticsAsync(
        DateTime? fromDate,
        DateTime? toDate)
    {
        var query = _context.Orders
            .Where(o => o.OrderStatus != "Cancelled");

        if (fromDate.HasValue)
        {
            var startDate = fromDate.Value.Date;
            query = query.Where(o => o.OrderDate >= startDate);
        }

        if (toDate.HasValue)
        {
            var endDate = toDate.Value.Date.AddDays(1);
            query = query.Where(o => o.OrderDate < endDate);
        }

        return await query
            .GroupBy(o => o.OrderDate.Date)
            .Select(group => new SalesStatisticDto
            {
                Date = group.Key,
                TotalSales = group.Sum(o => o.TotalAmount),
                OrderCount = group.Count()
            })
            .OrderBy(item => item.Date)
            .ToListAsync();
    }

    public async Task<List<OrderStatusSummaryDto>> GetOrderStatusSummaryAsync()
    {
        return await _context.Orders
            .GroupBy(o => o.OrderStatus)
            .Select(group => new OrderStatusSummaryDto
            {
                OrderStatus = group.Key,
                Count = group.Count()
            })
            .OrderBy(item => item.OrderStatus)
            .ToListAsync();
    }

    public async Task<List<ProductSalesDto>> GetProductSalesAsync()
    {
        return await _context.OrderItems
            .Where(oi => oi.Order.OrderStatus != "Cancelled")
            .GroupBy(oi => new
            {
                oi.ProductId,
                oi.Product.ProductName
            })
            .Select(group => new ProductSalesDto
            {
                ProductId = group.Key.ProductId,
                ProductName = group.Key.ProductName,
                QuantitySold = group.Sum(oi => oi.Quantity),
                TotalSales = group.Sum(
                    oi => oi.Quantity * oi.UnitPrice)
            })
            .OrderByDescending(item => item.TotalSales)
            .ToListAsync();
    }
}
