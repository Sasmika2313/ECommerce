
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

public class CartIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _adminClient;
    private readonly HttpClient _customerClient;
    private readonly HttpClient _anonymousClient;

    public CartIntegrationTests(CustomWebApplicationFactory factory)
    {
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

    [Fact]
    public async Task CartEndpoints_RequireAuthentication()
    {
        var response = await _anonymousClient.GetAsync("/api/cart");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Customer_CanAddAndViewCartItems()
    {
        var category = new
        {
            categoryName = $"CartCategory_{Guid.NewGuid():N}",
            description = "Cart test category"
        };

        var categoryResponse =
            await _adminClient.PostAsJsonAsync("/api/category", category);

        categoryResponse.EnsureSuccessStatusCode();

        var categoryResult =
            await categoryResponse.Content.ReadFromJsonAsync<CategoryResult>();

        var product = new
        {
            productName = $"CartProduct_{Guid.NewGuid():N}",
            description = "Cart integration test product",
            price = 500m,
            stock = 10,
            categoryId = categoryResult!.CategoryId
        };

        var productResponse =
            await _adminClient.PostAsJsonAsync("/api/product", product);

        productResponse.EnsureSuccessStatusCode();

        var productResult =
            await productResponse.Content.ReadFromJsonAsync<ProductResult>();

        var addResponse = await _customerClient.PostAsJsonAsync(
            "/api/cart/items",
            new
            {
                productId = productResult!.ProductId,
                quantity = 2
            });

        Assert.Equal(HttpStatusCode.OK, addResponse.StatusCode);

        var cartResponse =
            await _customerClient.GetAsync("/api/cart");

        Assert.Equal(HttpStatusCode.OK, cartResponse.StatusCode);

        var cart = await cartResponse.Content
            .ReadFromJsonAsync<CartResult>();

        Assert.NotNull(cart);
        Assert.Single(cart.Items);
        Assert.Equal(2, cart.Items[0].Quantity);
        Assert.Equal(1000m, cart.Total);
    }

    private class CategoryResult
    {
        public int CategoryId { get; set; }
    }

    private class ProductResult
    {
        public int ProductId { get; set; }
    }

    private class CartResult
    {
        public List<CartItemResult> Items { get; set; } = new();
        public decimal Total { get; set; }
    }

    private class CartItemResult
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
