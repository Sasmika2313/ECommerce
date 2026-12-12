
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ECommerce.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

public class InventoryDashboardIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _adminClient;
    private readonly HttpClient _customerClient;
    private readonly HttpClient _anonymousClient;

    public InventoryDashboardIntegrationTests(
        CustomWebApplicationFactory factory)
    {
        _factory = factory;

        _adminClient = factory.CreateClient();
        _customerClient = factory.CreateClient();
        _anonymousClient = factory.CreateClient();

        _adminClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", TestAuthHelper.CreateAdminToken());

        _customerClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", TestAuthHelper.CreateCustomerToken());
    }

    private async Task<int> CreateTestProductAsync(int stock = 10)
    {
        var categoryResponse = await _adminClient.PostAsJsonAsync(
            "/api/category",
            new
            {
                categoryName = $"InventoryCategory_{Guid.NewGuid():N}",
                description = "Inventory integration test category"
            });

        categoryResponse.EnsureSuccessStatusCode();

        var category =
            await categoryResponse.Content.ReadFromJsonAsync<CategoryResult>();

        Assert.NotNull(category);

        var productResponse = await _adminClient.PostAsJsonAsync(
            "/api/product",
            new
            {
                productName = $"InventoryProduct_{Guid.NewGuid():N}",
                description = "Inventory integration test product",
                price = 500m,
                stock,
                categoryId = category!.CategoryId
            });

        productResponse.EnsureSuccessStatusCode();

        var product =
            await productResponse.Content.ReadFromJsonAsync<ProductResult>();

        Assert.NotNull(product);

        return product!.ProductId;
    }

    // INVENTORY TESTS

    [Fact]
    public async Task InventoryEndpoints_RequireAdminRole()
    {
        var anonymousResponse =
            await _anonymousClient.GetAsync("/api/inventory");

        var customerResponse =
            await _customerClient.GetAsync("/api/inventory");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            anonymousResponse.StatusCode);

        Assert.Equal(
            HttpStatusCode.Forbidden,
            customerResponse.StatusCode);
    }

    [Fact]
    public async Task Admin_CanViewInventory()
    {
        var productId = await CreateTestProductAsync();

        var allResponse =
            await _adminClient.GetAsync("/api/inventory");

        var productResponse =
            await _adminClient.GetAsync(
                $"/api/inventory/{productId}");

        Assert.Equal(HttpStatusCode.OK, allResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, productResponse.StatusCode);

        var inventory =
            await productResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            productId,
            inventory.GetProperty("productId").GetInt32());

        Assert.Equal(
            10,
            inventory.GetProperty("availableStock").GetInt32());
    }

    [Fact]
    public async Task Admin_CanAdjustStock_AndProductStockStaysConsistent()
    {
        var productId = await CreateTestProductAsync(stock: 10);

        var response = await _adminClient.PostAsJsonAsync(
            $"/api/inventory/{productId}/adjust",
            new
            {
                quantity = 5,
                reason = "Restock"
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result =
            await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            15,
            result.GetProperty("availableStock").GetInt32());

        using var scope = _factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<ECommerceDbContext>();

        var product = await db.Products
            .SingleAsync(p => p.ProductId == productId);

        var inventory = await db.Inventories
            .SingleAsync(i => i.ProductId == productId);

        Assert.Equal(15, product.Stock);
        Assert.Equal(15, inventory.AvailableStock);
    }

    [Fact]
    public async Task Admin_CannotAdjustStockByZero()
    {
        var productId = await CreateTestProductAsync();

        var response = await _adminClient.PostAsJsonAsync(
            $"/api/inventory/{productId}/adjust",
            new
            {
                quantity = 0,
                reason = "Invalid adjustment"
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task Admin_CannotReduceStockBelowZero()
    {
        var productId = await CreateTestProductAsync(stock: 2);

        var response = await _adminClient.PostAsJsonAsync(
            $"/api/inventory/{productId}/adjust",
            new
            {
                quantity = -3,
                reason = "Stock correction"
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task Admin_CanUpdateReorderLevel()
    {
        var productId = await CreateTestProductAsync();

        var response = await _adminClient.PutAsJsonAsync(
            $"/api/inventory/{productId}/reorder-level",
            new
            {
                reorderLevel = 8
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result =
            await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            8,
            result.GetProperty("reorderLevel").GetInt32());
    }

    [Fact]
    public async Task Inventory_ReturnsNotFoundForUnknownProduct()
    {
        var response =
            await _adminClient.GetAsync("/api/inventory/999999");

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    // DASHBOARD TESTS

    [Fact]
    public async Task DashboardEndpoints_RequireAdminRole()
    {
        var anonymousResponse =
            await _anonymousClient.GetAsync(
                "/api/dashboard/summary");

        var customerResponse =
            await _customerClient.GetAsync(
                "/api/dashboard/summary");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            anonymousResponse.StatusCode);

        Assert.Equal(
            HttpStatusCode.Forbidden,
            customerResponse.StatusCode);
    }

    [Fact]
    public async Task Admin_CanAccessAllDashboardEndpoints()
    {
        var summaryResponse =
            await _adminClient.GetAsync(
                "/api/dashboard/summary");

        var salesResponse =
            await _adminClient.GetAsync(
                "/api/dashboard/sales");

        var orderStatusesResponse =
            await _adminClient.GetAsync(
                "/api/dashboard/order-statuses");

        var productSalesResponse =
            await _adminClient.GetAsync(
                "/api/dashboard/product-sales");

        Assert.Equal(HttpStatusCode.OK, summaryResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, salesResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, orderStatusesResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, productSalesResponse.StatusCode);
    }

    [Fact]
    public async Task DashboardSales_InvalidDateRange_ReturnsBadRequest()
    {
        var response = await _adminClient.GetAsync(
            "/api/dashboard/sales?fromDate=2026-12-12&toDate=2026-12-01");

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    private class CategoryResult
    {
        public int CategoryId { get; set; }
    }

    private class ProductResult
    {
        public int ProductId { get; set; }
    }
}
