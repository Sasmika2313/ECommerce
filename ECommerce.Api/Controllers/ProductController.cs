
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ECommerce.Api.DTOs;
using ECommerce.Api.Services;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductController : ControllerBase
{
    private readonly ProductService _service;

    public ProductController(ProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _service.GetAllProductsAsync();
        return Ok(products);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] ProductSearchRequestDto request)
    {
        try
        {
            var result = await _service.SearchProductsAsync(request);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid product ID.");

        var product = await _service.GetProductByIdAsync(id);

        if (product == null)
            return NotFound("Product not found.");

        return Ok(product);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(ProductCreateDto dto)
    {
        try
        {
            var product = await _service.CreateProductAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.ProductId },
                product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (DbUpdateException)
        {
            return Conflict("Unable to create product.");
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(
        int id, ProductUpdateDto dto)
    {
        if (id <= 0)
            return BadRequest("Invalid product ID.");

        try
        {
            var product = await _service.UpdateProductAsync(id, dto);

            if (product == null)
                return NotFound("Product not found.");

            return Ok(product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (DbUpdateException)
        {
            return Conflict("Unable to update product.");
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid product ID.");

        try
        {
            bool deleted = await _service.DeleteProductAsync(id);

            if (!deleted)
                return NotFound("Product not found.");

            return NoContent();
        }
        catch (DbUpdateException)
        {
            return Conflict(
                "Cannot delete this product because it is associated with an order or cart.");
        }
    }
}
