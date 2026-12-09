
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Services;

public class CartService
{
    private readonly ECommerceDbContext _context;

    public CartService(ECommerceDbContext context)
    {
        _context = context;
    }

    private async Task<Cart> GetOrCreateCartAsync(int userId)
    {
        var cart = await _context.Carts
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart != null)
            return cart;

        cart = new Cart { UserId = userId };

        _context.Carts.Add(cart);
        await _context.SaveChangesAsync();

        return cart;
    }

    public async Task<CartResponseDto> GetCartAsync(int userId)
    {
        var cart = await GetOrCreateCartAsync(userId);

        return await BuildCartResponseAsync(cart.CartId);
    }

    public async Task<CartResponseDto> AddItemAsync(
        int userId, AddCartItemDto request)
    {
        if (request.Quantity <= 0)
            throw new ArgumentException("Quantity must be positive.");

        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == request.ProductId);

        if (product == null || !product.IsActive)
            throw new ArgumentException("Product is unavailable.");

        var cart = await GetOrCreateCartAsync(userId);

        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(ci =>
                ci.CartId == cart.CartId &&
                ci.ProductId == request.ProductId);

        var newQuantity = request.Quantity +
            (existingItem?.Quantity ?? 0);

        if (newQuantity > product.Stock)
            throw new ArgumentException(
                $"Insufficient stock. Available stock: {product.Stock}.");

        if (existingItem == null)
        {
            _context.CartItems.Add(new CartItem
            {
                CartId = cart.CartId,
                ProductId = product.ProductId,
                Quantity = request.Quantity
            });
        }
        else
        {
            existingItem.Quantity = newQuantity;
        }

        await _context.SaveChangesAsync();

        return await BuildCartResponseAsync(cart.CartId);
    }

    public async Task<CartResponseDto> UpdateItemAsync(
        int userId, int cartItemId, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.");

        var item = await _context.CartItems
            .Include(ci => ci.Cart)
            .Include(ci => ci.Product)
            .FirstOrDefaultAsync(ci =>
                ci.CartItemId == cartItemId &&
                ci.Cart.UserId == userId);

        if (item == null)
            throw new KeyNotFoundException("Cart item not found.");

        if (!item.Product.IsActive)
            throw new ArgumentException("Product is unavailable.");

        if (quantity > item.Product.Stock)
            throw new ArgumentException(
                $"Insufficient stock. Available stock: {item.Product.Stock}.");

        item.Quantity = quantity;

        await _context.SaveChangesAsync();

        return await BuildCartResponseAsync(item.CartId);
    }

    public async Task<CartResponseDto> RemoveItemAsync(
        int userId, int cartItemId)
    {
        var item = await _context.CartItems
            .Include(ci => ci.Cart)
            .FirstOrDefaultAsync(ci =>
                ci.CartItemId == cartItemId &&
                ci.Cart.UserId == userId);

        if (item == null)
            throw new KeyNotFoundException("Cart item not found.");

        var cartId = item.CartId;

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();

        return await BuildCartResponseAsync(cartId);
    }

    private async Task<CartResponseDto> BuildCartResponseAsync(int cartId)
    {
        var items = await _context.CartItems
            .AsNoTracking()
            .Include(ci => ci.Product)
            .Where(ci => ci.CartId == cartId)
            .OrderBy(ci => ci.CartItemId)
            .Select(ci => new CartItemResponseDto
            {
                CartItemId = ci.CartItemId,
                ProductId = ci.ProductId,
                ProductName = ci.Product.ProductName,
                UnitPrice = ci.Product.Price,
                Quantity = ci.Quantity,
                AvailableStock = ci.Product.Stock
            })
            .ToListAsync();

        return new CartResponseDto
        {
            CartId = cartId,
            Items = items
        };
    }
}
