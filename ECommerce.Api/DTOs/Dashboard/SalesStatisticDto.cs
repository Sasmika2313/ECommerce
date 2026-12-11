
namespace ECommerce.Api.DTOs.Dashboard;

public class SalesStatisticDto
{
    public DateTime Date { get; set; }
    public decimal TotalSales { get; set; }
    public int OrderCount { get; set; }
}
