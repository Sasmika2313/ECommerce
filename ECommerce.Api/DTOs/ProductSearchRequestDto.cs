
namespace ECommerce.Api.DTOs;

public class ProductSearchRequestDto
{
	public string? Keyword { get; set; }

	public int? CategoryId { get; set; }

	public decimal? MinPrice { get; set; }

	public decimal? MaxPrice { get; set; }

	public string SortBy { get; set; } = "productName";

	public string SortOrder { get; set; } = "asc";

	public int PageNumber { get; set; } = 1;

	public int PageSize { get; set; } = 10;
}
