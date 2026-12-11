using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ECommerce.Api.Services;

public class OrderService
{
    private static readonly Dictionary<string, string> AllowedPaymentMethods =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Card"] = "Card",
            ["CreditCard"] = "CreditCard",
            ["DebitCard"] = "DebitCard",
            ["UPI"] = "UPI",
            ["NetBanking"] = "NetBanking",
            ["CashOnDelivery"] = "CashOnDelivery"
        };

    private static readonly Dictionary<string, string> AllowedOrderStatuses =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Pending"] = "Pending",
            ["Confirmed"] = "Confirmed",
            ["Shipped"] = "Shipped",
            ["Delivered"] = "Delivered",
            ["Cancelled"] = "Cancelled"
        };

    private static readonly HashSet<string> CancellableStatuses =
        new(StringComparer.OrdinalIgnoreCase) { "Pending", "Confirmed" };

    private readonly ECommerceDbContext _context;

    public OrderService(ECommerceDbContext context)
    {
        _context = context;
    }

    public async Task<OrderResponseDto> CheckoutAsync(
        int userId, CheckoutRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.DeliveryAddress) ||
            request.DeliveryAddress.Trim().Length < 5)
        {
            throw new ArgumentException(
                "Delivery address must be at least 5 characters long.");
        }

        if (string.IsNullOrWhiteSpace(request.PaymentMethod) ||
            !AllowedPaymentMethods.TryGetValue(
                request.PaymentMethod.Trim(), out var normalizedPaymentMethod))
        {
            throw new ArgumentException("Unsupported payment method.");
        }

        IDbContextTransaction? transaction = null;
        if (_context.Database.IsRelational())
        {
            transaction = await _context.Database.BeginTransactionAsync();
        }

        try
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .ThenInclude(p => p.Inventory)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || cart.CartItems.Count == 0)
                throw new ArgumentException("Your cart is empty.");

            var orderItems = new List<OrderItem>();
            decimal totalAmount = 0m;

            foreach (var cartItem in cart.CartItems)
            {
                if (cartItem.Quantity <= 0)
                    throw new ArgumentException("Item quantity must be positive.");

                if (cartItem.Product == null || !cartItem.Product.IsActive)
                {
                    throw new ArgumentException(
                        $"Product '{cartItem.Product?.ProductName ?? cartItem.ProductId.ToString()}' is unavailable.");
                }

                var availableStock = cartItem.Product.Inventory?.AvailableStock
     ?? cartItem.Product.Stock;

                if (cartItem.Quantity > availableStock)
                {
                    throw new ArgumentException(
                        $"Insufficient stock for '{cartItem.Product.ProductName}'. Available stock: {availableStock}.");
                }

                var unitPrice = cartItem.Product.Price;

                availableStock -= cartItem.Quantity;

                cartItem.Product.Stock = availableStock;

                if (cartItem.Product.Inventory != null)
                {
                    cartItem.Product.Inventory.AvailableStock = availableStock;
                    cartItem.Product.Inventory.LastUpdated = DateTime.UtcNow;
                }
                orderItems.Add(new OrderItem
                {
                    ProductId = cartItem.ProductId,
                    Product = cartItem.Product,
                    Quantity = cartItem.Quantity,
                    UnitPrice = unitPrice
                });

                totalAmount += unitPrice * cartItem.Quantity;
            }

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = totalAmount,
                OrderStatus = "Pending",
                DeliveryAddress = request.DeliveryAddress.Trim(),
                OrderItems = orderItems
            };

            var payment = new Payment
            {
                Order = order,
                PaymentMethod = normalizedPaymentMethod,
                Amount = totalAmount,
                PaymentStatus = "Pending"
            };

            if (request.SimulatePaymentFailure)
            {
                throw new InvalidOperationException(
                    "Payment processing failed. Order has been rolled back.");
            }

            payment.PaymentStatus = normalizedPaymentMethod == "CashOnDelivery"
                ? "Pending"
                : "Completed";
            order.OrderStatus = "Confirmed";
            order.Payment = payment;

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(cart.CartItems);

            await _context.SaveChangesAsync();

            if (transaction != null)
                await transaction.CommitAsync();

            return MapToDto(order);
        }
        catch
        {
            if (transaction != null)
                await transaction.RollbackAsync();

            _context.ChangeTracker.Clear();
            throw;
        }
        finally
        {
            if (transaction != null)
                await transaction.DisposeAsync();
        }
    }

    public async Task<List<OrderResponseDto>> GetCustomerOrdersAsync(int userId)
    {
        var orders = await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Include(o => o.Payment)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.OrderId)
            .ToListAsync();

        return orders.Select(MapToDto).ToList();
    }

    public async Task<OrderResponseDto> GetOrderByIdAsync(
        int userId, int orderId, bool isAdmin = false)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order == null)
            throw new KeyNotFoundException("Order not found.");

        if (!isAdmin && order.UserId != userId)
            throw new UnauthorizedAccessException(
                "You do not have permission to view this order.");

        return MapToDto(order);
    }

    public async Task<OrderResponseDto> CancelOrderAsync(
        int userId, int orderId, bool isAdmin = false)
    {
        IDbContextTransaction? transaction = null;
        if (_context.Database.IsRelational())
        {
            transaction = await _context.Database.BeginTransactionAsync();
        }

        try
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ThenInclude(p => p.Inventory)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
                throw new KeyNotFoundException("Order not found.");

            if (!isAdmin && order.UserId != userId)
                throw new UnauthorizedAccessException(
                    "You do not have permission to cancel this order.");

            if (!CancellableStatuses.Contains(order.OrderStatus))
            {
                throw new InvalidOperationException(
                    $"Orders with status '{order.OrderStatus}' cannot be cancelled.");
            }

            ApplyCancellation(order);

            await _context.SaveChangesAsync();

            if (transaction != null)
                await transaction.CommitAsync();

            return MapToDto(order);
        }
        catch
        {
            if (transaction != null)
                await transaction.RollbackAsync();

            _context.ChangeTracker.Clear();
            throw;
        }
        finally
        {
            if (transaction != null)
                await transaction.DisposeAsync();
        }
    }

    public async Task<OrderResponseDto> UpdateOrderStatusAsync(
        int orderId, string newStatus)
    {
        if (string.IsNullOrWhiteSpace(newStatus) ||
            !AllowedOrderStatuses.TryGetValue(
                newStatus.Trim(), out var normalizedStatus))
        {
            throw new ArgumentException("Invalid order status.");
        }

        IDbContextTransaction? transaction = null;
        if (_context.Database.IsRelational())
        {
            transaction = await _context.Database.BeginTransactionAsync();
        }

        try
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ThenInclude(p => p.Inventory)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
                throw new KeyNotFoundException("Order not found.");

            if (order.OrderStatus == "Cancelled" ||
                order.OrderStatus == "Delivered")
            {
                throw new InvalidOperationException(
                    $"Cannot change status of an order that is '{order.OrderStatus}'.");
            }

            if (normalizedStatus == "Cancelled")
            {
                if (!CancellableStatuses.Contains(order.OrderStatus))
                {
                    throw new InvalidOperationException(
                        $"Orders with status '{order.OrderStatus}' cannot be cancelled.");
                }

                ApplyCancellation(order);
            }
            else
            {
                order.OrderStatus = normalizedStatus;
                if (normalizedStatus == "Delivered" &&
                    order.Payment != null &&
                    order.Payment.PaymentStatus == "Pending")
                {
                    order.Payment.PaymentStatus = "Completed";
                }
            }

            await _context.SaveChangesAsync();

            if (transaction != null)
                await transaction.CommitAsync();

            return MapToDto(order);
        }
        catch
        {
            if (transaction != null)
                await transaction.RollbackAsync();

            _context.ChangeTracker.Clear();
            throw;
        }
        finally
        {
            if (transaction != null)
                await transaction.DisposeAsync();
        }
    }

    private static void ApplyCancellation(Order order)
    {
        order.OrderStatus = "Cancelled";

        foreach (var item in order.OrderItems)
        {
            item.Product.Stock += item.Quantity;

            if (item.Product.Inventory != null)
            {
                item.Product.Inventory.AvailableStock =
                    item.Product.Stock;

                item.Product.Inventory.LastUpdated = DateTime.UtcNow;
            }
        }

        if (order.Payment != null)
        {
            order.Payment.PaymentStatus =
                order.Payment.PaymentStatus == "Completed"
                    ? "Refunded"
                    : "Failed";
        }
    }

    private static OrderResponseDto MapToDto(Order order)
    {
        return new OrderResponseDto
        {
            OrderId = order.OrderId,
            UserId = order.UserId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            OrderStatus = order.OrderStatus,
            DeliveryAddress = order.DeliveryAddress,
            Items = order.OrderItems
                .OrderBy(oi => oi.OrderItemId)
                .Select(oi => new OrderItemResponseDto
                {
                    OrderItemId = oi.OrderItemId,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product?.ProductName ?? string.Empty,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice
                })
                .ToList(),
            Payment = order.Payment == null
                ? null
                : new PaymentResponseDto
                {
                    PaymentId = order.Payment.PaymentId,
                    OrderId = order.Payment.OrderId,
                    PaymentMethod = order.Payment.PaymentMethod,
                    Amount = order.Payment.Amount,
                    PaymentStatus = order.Payment.PaymentStatus
                }
        };
    }
}
