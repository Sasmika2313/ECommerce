using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Inventory;

public class StockAdjustmentDto
{
    // Positive quantity adds stock.
    // Negative quantity removes stock.
    // Zero is rejected by InventoryService.

    [Range(-1000000, 1000000)]
    public int Quantity { get; set; }

    [StringLength(200)]
    public string Reason { get; set; } = string.Empty;
}