using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs;

public class ProductSearchRequestDto
{
    [StringLength(100)]
    public string? Keyword { get; set; }

    [Range(1, int.MaxValue)]
    public int? CategoryId { get; set; }

    [Range(typeof(decimal), "0", "999999999")]
    public decimal? MinPrice { get; set; }

    [Range(typeof(decimal), "0", "999999999")]
    public decimal? MaxPrice { get; set; }

    [RegularExpression(
        "^(?i)(price|productname)$",
        ErrorMessage = "SortBy must be price or productName.")]
    public string SortBy { get; set; } = "productName";

    [RegularExpression(
        "^(?i)(asc|desc)$",
        ErrorMessage = "SortOrder must be asc or desc.")]
    public string SortOrder { get; set; } = "asc";

    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}