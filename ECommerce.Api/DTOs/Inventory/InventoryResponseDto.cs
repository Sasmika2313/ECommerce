
namespace ECommerce.Api.DTOs.Inventory;

public class InventoryResponseDto
{
    public int InventoryId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int AvailableStock { get; set; }
    public int ReorderLevel { get; set; }
    public DateTime LastUpdated { get; set; }
    public bool IsLowStock => AvailableStock > 0 &&
                              AvailableStock <= ReorderLevel;
    public bool IsOutOfStock => AvailableStock == 0;
}
