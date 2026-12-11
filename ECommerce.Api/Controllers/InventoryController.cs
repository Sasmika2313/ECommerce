
using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class InventoryController : ControllerBase
{
    private readonly InventoryService _service;

    public InventoryController(InventoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var inventories = await _service.GetAllAsync();
        return Ok(inventories);
    }

    [HttpGet("{productId:int}")]
    public async Task<IActionResult> GetByProductId(int productId)
    {
        if (productId <= 0)
            return BadRequest("Invalid product ID.");

        var inventory = await _service.GetByProductIdAsync(productId);

        if (inventory == null)
            return NotFound("Inventory record not found.");

        return Ok(inventory);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock()
    {
        var inventories = await _service.GetLowStockAsync();
        return Ok(inventories);
    }

    [HttpGet("out-of-stock")]
    public async Task<IActionResult> GetOutOfStock()
    {
        var inventories = await _service.GetOutOfStockAsync();
        return Ok(inventories);
    }

    [HttpPost("{productId:int}/adjust")]
    public async Task<IActionResult> AdjustStock(
        int productId,
        StockAdjustmentDto request)
    {
        if (productId <= 0)
            return BadRequest("Invalid product ID.");

        try
        {
            var inventory = await _service.AdjustStockAsync(
                productId, request);

            return Ok(inventory);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{productId:int}/reorder-level")]
    public async Task<IActionResult> UpdateReorderLevel(
        int productId,
        UpdateReorderLevelDto request)
    {
        if (productId <= 0)
            return BadRequest("Invalid product ID.");

        try
        {
            var inventory = await _service.UpdateReorderLevelAsync(
                productId, request);

            if (inventory == null)
                return NotFound("Inventory record not found.");

            return Ok(inventory);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
