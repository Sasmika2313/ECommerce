
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Microsoft.EntityFrameworkCore;

public class CartServiceTests
{
    private readonly ECommerceDbContext _context;
    private readonly CartService _service;

    public CartServiceTests()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ECommerceDbContext(options);
        _service = new CartService(_context);

        SeedData();
    }

    private void SeedData()
    {
        var user = new User
        {
            UserId = 1,
            Name = "Test User",
            Email = "test@example.com",
            PasswordHash = "test",
            Role = "Customer"
        };

        var category = new Category
        {
            CategoryName = "Electronics",
            Description = "Electronic products"
        };

        _context.Users.Add(user);

        _context.Products.Add(new Product
        {
            ProductName = "Laptop",
            Description = "Gaming laptop",
            Price = 50000,
            Stock = 10,
            Category = category,
            IsActive = true
        });

        _context.SaveChanges();
    }

    [Fact]
    public async Task AddItemAsync_AddsProductToCart()
    {
        var cart = await _service.AddItemAsync(
            1,
            new AddCartItemDto
            {
                ProductId = 1,
                Quantity = 2
            });

        Assert.Single(cart.Items);
        Assert.Equal(2, cart.Items[0].Quantity);
        Assert.Equal(100000, cart.Total);
    }

    [Fact]
    public async Task AddItemAsync_IncreasesExistingQuantity()
    {
        await _service.AddItemAsync(
            1,
            new AddCartItemDto { ProductId = 1, Quantity = 2 });

        var cart = await _service.AddItemAsync(
            1,
            new AddCartItemDto { ProductId = 1, Quantity = 3 });

        Assert.Single(cart.Items);
        Assert.Equal(5, cart.Items[0].Quantity);
    }

    [Fact]
    public async Task AddItemAsync_WhenStockInsufficient_ThrowsException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.AddItemAsync(
                1,
                new AddCartItemDto
                {
                    ProductId = 1,
                    Quantity = 11
                }));
    }

    [Fact]
    public async Task AddItemAsync_WhenProductUnavailable_ThrowsException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.AddItemAsync(
                1,
                new AddCartItemDto
                {
                    ProductId = 999,
                    Quantity = 1
                }));
    }

    [Fact]
    public async Task AddItemAsync_WhenQuantityIsZero_ThrowsException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.AddItemAsync(
                1,
                new AddCartItemDto
                {
                    ProductId = 1,
                    Quantity = 0
                }));
    }

    [Fact]
    public async Task UpdateItemAsync_UpdatesQuantity()
    {
        var cart = await _service.AddItemAsync(
            1,
            new AddCartItemDto { ProductId = 1, Quantity = 2 });

        var itemId = cart.Items[0].CartItemId;

        var updated = await _service.UpdateItemAsync(1, itemId, 4);

        Assert.Equal(4, updated.Items[0].Quantity);
        Assert.Equal(200000, updated.Total);
    }

    [Fact]
    public async Task UpdateItemAsync_WhenQuantityExceedsStock_ThrowsException()
    {
        var cart = await _service.AddItemAsync(
            1,
            new AddCartItemDto { ProductId = 1, Quantity = 2 });

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.UpdateItemAsync(1, cart.Items[0].CartItemId, 11));
    }

    [Fact]
    public async Task RemoveItemAsync_RemovesProduct()
    {
        var cart = await _service.AddItemAsync(
            1,
            new AddCartItemDto { ProductId = 1, Quantity = 2 });

        var updated = await _service.RemoveItemAsync(
            1, cart.Items[0].CartItemId);

        Assert.Empty(updated.Items);
        Assert.Equal(0, updated.Total);
    }

    [Fact]
    public async Task GetCartAsync_ReturnsEmptyCartForNewUser()
    {
        var cart = await _service.GetCartAsync(1);

        Assert.Empty(cart.Items);
        Assert.Equal(0, cart.Total);
    }
}
