using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs;

public class CategoryUpdateDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}