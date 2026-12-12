using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Inventory;

public class UpdateReorderLevelDto
{
    [Range(0, int.MaxValue)]
    public int ReorderLevel { get; set; }
}