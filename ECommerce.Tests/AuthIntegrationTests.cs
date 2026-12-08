
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ECommerce.Api.Data;
using ECommerce.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

public class AuthIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public AuthIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private static object RegisterData(string email) => new
    {
        name = "Test User",
        email,
        password = "TestPassword@123"
    };

    [Fact]
    public async Task Register_CreatesUserWithHashedPassword()
    {
        var email = $"test_{Guid.NewGuid()}@example.com";

        var response = await _client.PostAsJsonAsync(
            "/api/auth/register", RegisterData(email));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ECommerceDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        var user = await db.Users.SingleAsync(u => u.Email == email);

        Assert.Equal("Customer", user.Role);
        Assert.True(user.IsActive);
        Assert.NotEqual("TestPassword@123", user.PasswordHash);
        Assert.Equal(
            PasswordVerificationResult.Success,
            hasher.VerifyHashedPassword(user, user.PasswordHash, "TestPassword@123"));
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsConflict()
    {
        var email = $"duplicate_{Guid.NewGuid()}@example.com";

        var first = await _client.PostAsJsonAsync(
            "/api/auth/register", RegisterData(email));

        var second = await _client.PostAsJsonAsync(
            "/api/auth/register", RegisterData(email));

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsJwt()
    {
        var email = $"login_{Guid.NewGuid()}@example.com";

        await _client.PostAsJsonAsync(
            "/api/auth/register", RegisterData(email));

        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            email,
            password = "TestPassword@123"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var token = json.GetProperty("token").GetString();

        Assert.False(string.IsNullOrWhiteSpace(token));

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var protectedResponse = await _client.GetAsync("/api/Product");

        Assert.Equal(HttpStatusCode.OK, protectedResponse.StatusCode);
    }

    [Fact]
    public async Task Login_InvalidPassword_ReturnsUnauthorized()
    {
        var email = $"invalid_{Guid.NewGuid()}@example.com";

        await _client.PostAsJsonAsync(
            "/api/auth/register", RegisterData(email));

        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            email,
            password = "WrongPassword@123"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Products_InvalidToken_ReturnsUnauthorized()
    {
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", "invalid-token");

        var response = await _client.GetAsync("/api/Product");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Products_ExpiredToken_ReturnsUnauthorized()
    {
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", TestAuthHelper.CreateExpiredToken());

        var response = await _client.GetAsync("/api/Product");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Customer_CannotCreateProduct()
    {
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", TestAuthHelper.CreateCustomerToken());

        var response = await _client.PostAsJsonAsync("/api/Product", new { });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }


    [Fact]
    public async Task Admin_CanCreateProduct()
    {
        // Arrange: Create a category in the test database.
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ECommerceDbContext>();

        var category = new Category
        {
            CategoryName = $"Test Category {Guid.NewGuid()}",
            Description = "Category for product integration test",
            IsActive = true
        };

        db.Categories.Add(category);
        await db.SaveChangesAsync();

        // Authenticate as Admin.
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", TestAuthHelper.CreateAdminToken());

        // Act: Create a product.
        var response = await _client.PostAsJsonAsync("/api/Product", new
        {
            productName = "Test Laptop",
            description = "Integration test product",
            price = 50000,
            stock = 10,
            categoryId = category.CategoryId
        });

        // Assert.
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var product = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            "Test Laptop",
            product.GetProperty("productName").GetString());

        Assert.Equal(
            category.CategoryId,
            product.GetProperty("categoryId").GetInt32());
    }

    [Fact]
    public async Task Customer_CanReadProducts()
    {
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", TestAuthHelper.CreateCustomerToken());

        var response = await _client.GetAsync("/api/Product");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Products_NoToken_ReturnsUnauthorized()
    {
        _client.DefaultRequestHeaders.Authorization = null;

        var response = await _client.GetAsync("/api/Product");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
