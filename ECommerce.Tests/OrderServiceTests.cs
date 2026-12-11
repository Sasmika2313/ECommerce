using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Microsoft.EntityFrameworkCore;

public class OrderServiceTests
{
    private readonly ECommerceDbContext _context;
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ECommerceDbContext(options);
        _service = new OrderService(_context);

        SeedData();
    }

    private void SeedData()
    {
        _context.Users.AddRange(
            new User
            {
                UserId = 1,
                Name = "Customer One",
                Email = "customer1@example.com",
                PasswordHash = "hash",
                Role = "Customer"
            },
            new User
            {
                UserId = 2,
                Name = "Customer Two",
                Email = "customer2@example.com",
                PasswordHash = "hash",
                Role = "Customer"
            });

        var category = new Category
        {
            CategoryName = "Electronics",
            Description = "Electronic devices"
        };

        _context.Products.AddRange(
            new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Description = "Ultrabook",
                Price = 50000m,
                Stock = 5,
                Category = category,
                IsActive = true
            },
            new Product
            {
                ProductId = 2,
                ProductName = "Mouse",
                Description = "Wireless mouse",
                Price = 1500m,
                Stock = 2,
                Category = category,
                IsActive = true
            });

        _context.SaveChanges();
    }

    private void AddCartForUser(int userId, params (int productId, int quantity)[] items)
    {
        var cart = new Cart { UserId = userId };
        foreach (var (productId, quantity) in items)
        {
            cart.CartItems.Add(new CartItem
            {
                ProductId = productId,
                Quantity = quantity
            });
        }

        _context.Carts.Add(cart);
        _context.SaveChanges();
    }

    [Fact]
    public async Task CheckoutAsync_CreatesOrderCalculatesTotalDecrementsStockAndClearsCart()
    {
        AddCartForUser(1, (1, 2), (2, 1));

        var order = await _service.CheckoutAsync(1, new CheckoutRequestDto
        {
            DeliveryAddress = "123 Main Street, Bengaluru, 560001",
            PaymentMethod = "Card"
        });

        Assert.Equal(1, order.UserId);
        Assert.Equal("Confirmed", order.OrderStatus);
        Assert.Equal(101500m, order.TotalAmount);
        Assert.Equal(2, order.Items.Count);
        Assert.NotNull(order.Payment);
        Assert.Equal("Completed", order.Payment!.PaymentStatus);
        Assert.Equal(101500m, order.Payment.Amount);

        var laptop = await _context.Products.FindAsync(1);
        var mouse = await _context.Products.FindAsync(2);
        Assert.Equal(3, laptop!.Stock);
        Assert.Equal(1, mouse!.Stock);

        var remainingCartItems = await _context.CartItems.ToListAsync();
        Assert.Empty(remainingCartItems);
    }

    [Fact]
    public async Task CheckoutAsync_PreservesHistoricalUnitPriceWhenProductPriceChanges()
    {
        AddCartForUser(1, (1, 1));

        var order = await _service.CheckoutAsync(1, new CheckoutRequestDto
        {
            DeliveryAddress = "123 Main Street, Bengaluru, 560001",
            PaymentMethod = "UPI"
        });

        var laptop = await _context.Products.FindAsync(1);
        laptop!.Price = 60000m;
        await _context.SaveChangesAsync();

        var fetched = await _service.GetOrderByIdAsync(1, order.OrderId);
        Assert.Equal(50000m, fetched.Items[0].UnitPrice);
        Assert.Equal(50000m, fetched.TotalAmount);
    }

    [Fact]
    public async Task CheckoutAsync_WhenCartIsEmpty_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CheckoutAsync(1, new CheckoutRequestDto
            {
                DeliveryAddress = "123 Main Street, Bengaluru, 560001",
                PaymentMethod = "Card"
            }));
    }

    [Fact]
    public async Task CheckoutAsync_WhenQuantityIsInvalid_ThrowsArgumentException()
    {
        AddCartForUser(1, (1, 0));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CheckoutAsync(1, new CheckoutRequestDto
            {
                DeliveryAddress = "123 Main Street, Bengaluru, 560001",
                PaymentMethod = "Card"
            }));
    }

    [Fact]
    public async Task CheckoutAsync_WhenInsufficientStock_RollsBackAllStockAndOrderChanges()
    {
        AddCartForUser(1, (1, 2), (2, 10));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CheckoutAsync(1, new CheckoutRequestDto
            {
                DeliveryAddress = "123 Main Street, Bengaluru, 560001",
                PaymentMethod = "Card"
            }));

        var laptop = await _context.Products.FindAsync(1);
        var mouse = await _context.Products.FindAsync(2);
        Assert.Equal(5, laptop!.Stock);
        Assert.Equal(2, mouse!.Stock);
        Assert.Empty(await _context.Orders.ToListAsync());
        Assert.Equal(2, await _context.CartItems.CountAsync());
    }

    [Fact]
    public async Task CheckoutAsync_WhenPaymentFails_RollsBackOrderAndStock()
    {
        AddCartForUser(1, (1, 2));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CheckoutAsync(1, new CheckoutRequestDto
            {
                DeliveryAddress = "123 Main Street, Bengaluru, 560001",
                PaymentMethod = "Card",
                SimulatePaymentFailure = true
            }));

        var laptop = await _context.Products.FindAsync(1);
        Assert.Equal(5, laptop!.Stock);
        Assert.Empty(await _context.Orders.ToListAsync());
        Assert.Empty(await _context.Payments.ToListAsync());
        Assert.Single(await _context.CartItems.ToListAsync());
    }

    [Fact]
    public async Task GetCustomerOrdersAsync_ReturnsOnlyOwnOrders()
    {
        AddCartForUser(1, (1, 1));
        await _service.CheckoutAsync(1, new CheckoutRequestDto
        {
            DeliveryAddress = "123 Main Street, Bengaluru, 560001",
            PaymentMethod = "Card"
        });

        AddCartForUser(2, (2, 1));
        await _service.CheckoutAsync(2, new CheckoutRequestDto
        {
            DeliveryAddress = "456 Park Avenue, Mumbai, 400001",
            PaymentMethod = "CashOnDelivery"
        });

        var user1Orders = await _service.GetCustomerOrdersAsync(1);
        Assert.Single(user1Orders);
        Assert.Equal(1, user1Orders[0].UserId);
    }

    [Fact]
    public async Task GetOrderByIdAsync_WhenOwnedByAnotherCustomer_ThrowsUnauthorized()
    {
        AddCartForUser(1, (1, 1));
        var order = await _service.CheckoutAsync(1, new CheckoutRequestDto
        {
            DeliveryAddress = "123 Main Street, Bengaluru, 560001",
            PaymentMethod = "Card"
        });

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _service.GetOrderByIdAsync(2, order.OrderId));
    }

    [Fact]
    public async Task CancelOrderAsync_WhenEligible_CancelsRestoresStockAndRefundsPayment()
    {
        AddCartForUser(1, (1, 2));
        var order = await _service.CheckoutAsync(1, new CheckoutRequestDto
        {
            DeliveryAddress = "123 Main Street, Bengaluru, 560001",
            PaymentMethod = "Card"
        });

        var cancelled = await _service.CancelOrderAsync(1, order.OrderId);

        Assert.Equal("Cancelled", cancelled.OrderStatus);
        Assert.Equal("Refunded", cancelled.Payment!.PaymentStatus);

        var laptop = await _context.Products.FindAsync(1);
        Assert.Equal(5, laptop!.Stock);
    }

    [Fact]
    public async Task CancelOrderAsync_WhenShipped_ThrowsInvalidOperationException()
    {
        AddCartForUser(1, (1, 1));
        var order = await _service.CheckoutAsync(1, new CheckoutRequestDto
        {
            DeliveryAddress = "123 Main Street, Bengaluru, 560001",
            PaymentMethod = "Card"
        });

        await _service.UpdateOrderStatusAsync(order.OrderId, "Shipped");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CancelOrderAsync(1, order.OrderId));
    }

    [Fact]
    public async Task CancelOrderAsync_WhenOwnedByAnotherCustomer_ThrowsUnauthorized()
    {
        AddCartForUser(1, (1, 1));
        var order = await _service.CheckoutAsync(1, new CheckoutRequestDto
        {
            DeliveryAddress = "123 Main Street, Bengaluru, 560001",
            PaymentMethod = "Card"
        });

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _service.CancelOrderAsync(2, order.OrderId));
    }
}

