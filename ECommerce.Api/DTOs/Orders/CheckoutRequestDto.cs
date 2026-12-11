using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Orders;

public class CheckoutRequestDto
{
    [Required]
    [StringLength(500, MinimumLength = 5)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string PaymentMethod { get; set; } = "Card";

    public bool SimulatePaymentFailure { get; set; } = false;
}

