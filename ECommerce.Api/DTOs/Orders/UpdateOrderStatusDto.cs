using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Orders;

public class UpdateOrderStatusDto
{
    [Required]
    [StringLength(30)]
    public string OrderStatus { get; set; } = string.Empty;
}

