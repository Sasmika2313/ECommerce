
using ECommerce.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class DashboardController : ControllerBase
{
    private readonly DashboardService _service;

    public DashboardController(DashboardService service)
    {
        _service = service;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var summary = await _service.GetSummaryAsync();
        return Ok(summary);
    }

    [HttpGet("sales")]
    public async Task<IActionResult> GetSalesStatistics(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        if (fromDate.HasValue &&
            toDate.HasValue &&
            fromDate.Value.Date > toDate.Value.Date)
        {
            return BadRequest(
                "From date cannot be later than to date.");
        }

        var statistics = await _service.GetSalesStatisticsAsync(
            fromDate, toDate);

        return Ok(statistics);
    }

    [HttpGet("order-statuses")]
    public async Task<IActionResult> GetOrderStatusSummary()
    {
        var summary = await _service.GetOrderStatusSummaryAsync();
        return Ok(summary);
    }

    [HttpGet("product-sales")]
    public async Task<IActionResult> GetProductSales()
    {
        var sales = await _service.GetProductSalesAsync();
        return Ok(sales);
    }
}
