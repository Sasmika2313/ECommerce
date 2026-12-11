using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

public class OrderIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _adminClient;
    private readonly HttpClient _customerClient;
    private readonly HttpClient _otherCustomerClient;
    private readonly HttpClient _anonymousClient;

    public OrderIntegrationTests(CustomWebApplicationFactory factory)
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
                "Bearer", CreateCustomerTokenForUser("2"));
    }

    private static string CreateCustomerTokenForUser(string userId)
    {
        const string key = "TestKey12345678901234567890123456789012";
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, $"Customer {userId}"),
            new Claim(ClaimTypes.Email, $"customer{userId}@test.com"),
            new Claim(ClaimTypes.Role, "Customer")
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "ECommerce.Api",
            audience: "ECommerce.UI",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private async Task<int> CreateTestProductAsync(decimal price = 1200m, int stock = 10)
    {
        var categoryResponse = await _adminClient.PostAsJsonAsync(
            "/api/category",
            new
            {
                categoryName = $"OrderCat_{Guid.NewGuid():N}",
                description = "Order test category"
            });
        categoryResponse.EnsureSuccessStatusCode();
        var category = await categoryResponse.Content.ReadFromJsonAsync<CategoryResult>();

        var productResponse = await _adminClient.PostAsJsonAsync(
            "/api/product",
            new
            {
                productName = $"OrderProd_{Guid.NewGuid():N}",
                description = "Order test product",
                price,
                stock,
                categoryId = category!.CategoryId
            });
        productResponse.EnsureSuccessStatusCode();
        var product = await productResponse.Content.ReadFromJsonAsync<ProductResult>();
        return product!.ProductId;
    }

    [Fact]
    public async Task OrderEndpoints_RequireAuthentication()
    {
        var response = await _anonymousClient.GetAsync("/api/order");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Customer_CanCheckoutViewHistoryDetailsAndCancelOrder()
    {
        var productId = await CreateTestProductAsync(price: 1500m, stock: 8);

        var addCartResponse = await _customerClient.PostAsJsonAsync(
            "/api/cart/items",
            new { productId, quantity = 2 });
        addCartResponse.EnsureSuccessStatusCode();

        var checkoutResponse = await _customerClient.PostAsJsonAsync(
            "/api/order/checkout",
            new
            {
                deliveryAddress = "221B Baker Street, London, 560001",
                paymentMethod = "Card"
            });

        Assert.Equal(HttpStatusCode.Created, checkoutResponse.StatusCode);

        var order = await checkoutResponse.Content.ReadFromJsonAsync<OrderResult>();
        Assert.NotNull(order);
        Assert.Equal("Confirmed", order!.OrderStatus);
        Assert.Equal(3000m, order.TotalAmount);
        Assert.Equal("Completed", order.Payment!.PaymentStatus);

        var historyResponse = await _customerClient.GetAsync("/api/order");
        Assert.Equal(HttpStatusCode.OK, historyResponse.StatusCode);
        var history = await historyResponse.Content.ReadFromJsonAsync<List<OrderResult>>();
        Assert.Contains(history!, o => o.OrderId == order.OrderId);

        var detailsResponse = await _customerClient.GetAsync($"/api/order/{order.OrderId}");
        Assert.Equal(HttpStatusCode.OK, detailsResponse.StatusCode);

        var cancelResponse = await _customerClient.PostAsync(
            $"/api/order/{order.OrderId}/cancel", null);
        Assert.Equal(HttpStatusCode.OK, cancelResponse.StatusCode);
        var cancelled = await cancelResponse.Content.ReadFromJsonAsync<OrderResult>();
        Assert.Equal("Cancelled", cancelled!.OrderStatus);
        Assert.Equal("Refunded", cancelled.Payment!.PaymentStatus);
    }

    [Fact]
    public async Task Customer_CannotAccessOrCancelAnotherCustomersOrder()
    {
        var productId = await CreateTestProductAsync();

        await _customerClient.PostAsJsonAsync(
            "/api/cart/items",
            new { productId, quantity = 1 });

        var checkoutResponse = await _customerClient.PostAsJsonAsync(
            "/api/order/checkout",
            new
            {
                deliveryAddress = "42 MG Road, Bengaluru, 560001",
                paymentMethod = "UPI"
            });
        var order = await checkoutResponse.Content.ReadFromJsonAsync<OrderResult>();

        var otherGet = await _otherCustomerClient.GetAsync($"/api/order/{order!.OrderId}");
        Assert.Equal(HttpStatusCode.Forbidden, otherGet.StatusCode);

        var otherCancel = await _otherCustomerClient.PostAsync(
            $"/api/order/{order.OrderId}/cancel", null);
        Assert.Equal(HttpStatusCode.Forbidden, otherCancel.StatusCode);
    }

    [Fact]
    public async Task Customer_CannotCancelShippedOrder()
    {
        var productId = await CreateTestProductAsync();

        await _customerClient.PostAsJsonAsync(
            "/api/cart/items",
            new { productId, quantity = 1 });

        var checkoutResponse = await _customerClient.PostAsJsonAsync(
            "/api/order/checkout",
            new
            {
                deliveryAddress = "77 Brigade Road, Bengaluru, 560001",
                paymentMethod = "Card"
            });
        var order = await checkoutResponse.Content.ReadFromJsonAsync<OrderResult>();

        var statusResponse = await _adminClient.PutAsJsonAsync(
            $"/api/order/{order!.OrderId}/status",
            new { orderStatus = "Shipped" });
        Assert.Equal(HttpStatusCode.OK, statusResponse.StatusCode);

        var cancelResponse = await _customerClient.PostAsync(
            $"/api/order/{order.OrderId}/cancel", null);
        Assert.Equal(HttpStatusCode.BadRequest, cancelResponse.StatusCode);
    }

    private class CategoryResult
    {
        public int CategoryId { get; set; }
    }

    private class ProductResult
    {
        public int ProductId { get; set; }
    }

    private class OrderResult
    {
        public int OrderId { get; set; }
        public string OrderStatus { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public PaymentResult? Payment { get; set; }
    }

    private class PaymentResult
    {
        public string PaymentStatus { get; set; } = string.Empty;
    }
}

