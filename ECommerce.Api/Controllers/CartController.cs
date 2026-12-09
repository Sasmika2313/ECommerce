
using System.Security.Claims;
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")]
public class CartController : ControllerBase
{
    private readonly CartService _service;

    public CartController(CartService service)
    {
        _service = service;
    }

    private int GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var id))
            throw new InvalidOperationException("Invalid user identity.");

        return id;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        return Ok(await _service.GetCartAsync(GetUserId()));
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem(AddCartItemDto request)
    {
        try
        {
            var cart = await _service.AddItemAsync(GetUserId(), request);
            return Ok(cart);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("items/{cartItemId:int}")]
    public async Task<IActionResult> UpdateItem(
        int cartItemId, UpdateCartItemDto request)
    {
        if (cartItemId <= 0)
            return BadRequest("Invalid cart item ID.");

        try
        {
            var cart = await _service.UpdateItemAsync(
                GetUserId(), cartItemId, request.Quantity);

            return Ok(cart);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("items/{cartItemId:int}")]
    public async Task<IActionResult> RemoveItem(int cartItemId)
    {
        if (cartItemId <= 0)
            return BadRequest("Invalid cart item ID.");

        try
        {
            var cart = await _service.RemoveItemAsync(
                GetUserId(), cartItemId);

            return Ok(cart);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
