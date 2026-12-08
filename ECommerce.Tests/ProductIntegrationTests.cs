
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

public class ProductIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", TestAuthHelper.CreateAdminToken());
    }

    private async Task<int> CreateCategory()
    {
        var category = new
        {
            categoryName = $"Category_{Guid.NewGuid():N}",
            description = "Test category"
        };

        var response = await _client.PostAsJsonAsync("/api/category", category);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<CategoryResponse>();
        return result!.CategoryId;
    }

    private async Task<int> CreateProduct()
    {
        var categoryId = await CreateCategory();

        var product = new
        {
            productName = $"Product_{Guid.NewGuid():N}",
            description = "Test product",
            price = 500.00m,
            stock = 10,
            categoryId
        };

        var response = await _client.PostAsJsonAsync("/api/product", product);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ProductResponse>();
        return result!.ProductId;
    }

    [Fact]
    public async Task GetAllProducts_ReturnsSuccess()
    {
        var response = await _client.GetAsync("/api/product");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_ReturnsCreated()
    {
        var categoryId = await CreateCategory();

        var product = new
        {
            productName = $"WirelessKeyboard_{Guid.NewGuid():N}",
            description = "Bluetooth keyboard",
            price = 899.00m,
            stock = 20,
            categoryId
        };

        var response = await _client.PostAsJsonAsync("/api/product", product);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task GetProductById_ReturnsProduct()
    {
        var productId = await CreateProduct();

        var response = await _client.GetAsync($"/api/product/{productId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetProductById_WhenNotFound_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/product/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateProduct_ReturnsSuccess()
    {
        var productId = await CreateProduct();
        var categoryId = await CreateCategory();

        var updatedProduct = new
        {
            productName = "Updated Product",
            description = "Updated description",
            price = 1200.00m,
            stock = 15,
            categoryId,
            isActive = true
        };

        var response = await _client.PutAsJsonAsync(
            $"/api/product/{productId}", updatedProduct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task DeleteProduct_ReturnsNoContent()
    {
        var productId = await CreateProduct();

        var response = await _client.DeleteAsync($"/api/product/{productId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task DeleteProduct_WhenNotFound_ReturnsNotFound()
    {
        var response = await _client.DeleteAsync("/api/product/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private class CategoryResponse
    {
        public int CategoryId { get; set; }
    }

    private class ProductResponse
    {
        public int ProductId { get; set; }
    }
}
