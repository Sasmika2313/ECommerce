
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

public class CartIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _adminClient;
    private readonly HttpClient _customerClient;
    private readonly HttpClient _otherCustomerClient;
    private readonly HttpClient _anonymousClient;

    public CartIntegrationTests(CustomWebApplicationFactory factory)
    {
        _adminClient = factory.CreateClient();
        _customerClient = factory.CreateClient();
        _otherCustomerClient = factory.CreateClient();
        _anonymousClient = factory.CreateClient();

        _adminClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", TestAuthHelper.CreateAdminToken());

        _customerClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", TestAuthHelper.CreateCustomerToken());

        _otherCustomerClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                TestAuthHelper.CreateCustomerTokenForUser("2"));
    }

    [Fact]
    public async Task CartEndpoints_RequireAuthentication()
    {
        var response = await _anonymousClient.GetAsync("/api/cart");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task CartEndpoints_RequireCustomerRole()
    {
        var response = await _adminClient.GetAsync("/api/cart");

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    [Fact]
    public async Task Customer_CanAddAndViewCartItems()
    {
        var productId = await CreateTestProductAsync();

        var addResponse = await _customerClient.PostAsJsonAsync(
            "/api/cart/items",
            new
            {
                productId,
                quantity = 2
            });

        Assert.Equal(HttpStatusCode.OK, addResponse.StatusCode);

        var cartResponse =
            await _customerClient.GetAsync("/api/cart");

        Assert.Equal(HttpStatusCode.OK, cartResponse.StatusCode);

        var cart = await cartResponse.Content
            .ReadFromJsonAsync<CartResult>();

        Assert.NotNull(cart);

        var item = Assert.Single(
            cart!.Items,
            i => i.ProductId == productId);

        Assert.Equal(2, item.Quantity);
    }

    [Fact]
    public async Task Customer_CannotUpdateAnotherCustomersCartItem()
    {
        var productId = await CreateTestProductAsync();

        var addResponse = await _customerClient.PostAsJsonAsync(
            "/api/cart/items",
            new
            {
                productId,
                quantity = 2
            });

        addResponse.EnsureSuccessStatusCode();

        var cart = await addResponse.Content
            .ReadFromJsonAsync<CartResult>();

        Assert.NotNull(cart);

        var item = Assert.Single(
            cart!.Items,
            i => i.ProductId == productId);

        var response = await _otherCustomerClient.PutAsJsonAsync(
            $"/api/cart/items/{item.CartItemId}",
            new
            {
                quantity = 5
            });

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);

        var originalCart = await _customerClient.GetAsync("/api/cart");

        var originalResult = await originalCart.Content
            .ReadFromJsonAsync<CartResult>();

        Assert.NotNull(originalResult);

        var originalItem = Assert.Single(
            originalResult!.Items,
            i => i.ProductId == productId);

        Assert.Equal(2, originalItem.Quantity);
    }

    [Fact]
    public async Task Customer_CannotDeleteAnotherCustomersCartItem()
    {
        var productId = await CreateTestProductAsync();

        var addResponse = await _customerClient.PostAsJsonAsync(
            "/api/cart/items",
            new
            {
                productId,
                quantity = 2
            });

        addResponse.EnsureSuccessStatusCode();

        var cart = await addResponse.Content
            .ReadFromJsonAsync<CartResult>();

        Assert.NotNull(cart);

        var item = Assert.Single(
            cart!.Items,
            i => i.ProductId == productId);

        var response = await _otherCustomerClient.DeleteAsync(
            $"/api/cart/items/{item.CartItemId}");

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);

        var originalCart = await _customerClient.GetAsync("/api/cart");

        var originalResult = await originalCart.Content
            .ReadFromJsonAsync<CartResult>();

        Assert.NotNull(originalResult);

        Assert.Contains(
            originalResult!.Items,
            i => i.ProductId == productId);
    }

    private async Task<int> CreateTestProductAsync()
    {
        var categoryResponse = await _adminClient.PostAsJsonAsync(
            "/api/category",
            new
            {
                categoryName = $"CartCategory_{Guid.NewGuid():N}",
                description = "Cart integration test category"
            });

        categoryResponse.EnsureSuccessStatusCode();

        var category = await categoryResponse.Content
            .ReadFromJsonAsync<CategoryResult>();

        Assert.NotNull(category);

        var productResponse = await _adminClient.PostAsJsonAsync(
            "/api/product",
            new
            {
                productName = $"CartProduct_{Guid.NewGuid():N}",
                description = "Cart integration test product",
                price = 500m,
                stock = 10,
                categoryId = category!.CategoryId
            });

        productResponse.EnsureSuccessStatusCode();

        var product = await productResponse.Content
            .ReadFromJsonAsync<ProductResult>();

        Assert.NotNull(product);

        return product!.ProductId;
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
        public int CartItemId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }
    }
}
