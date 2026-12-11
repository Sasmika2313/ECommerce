
namespace ECommerce.Api.DTOs.Inventory;

public class StockAdjustmentDto
{
    // Positive quantity adds stock.
    // Negative quantity removes stock.
    public int Quantity { get; set; }

    public string Reason { get; set; } = string.Empty;
}
