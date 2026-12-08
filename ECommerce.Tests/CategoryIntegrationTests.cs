
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

public class CategoryIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CategoryIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", TestAuthHelper.CreateAdminToken());
    }

    [Fact]
    public async Task GetAllCategories_ReturnsSuccess()
    {
        var response = await _client.GetAsync("/api/category");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateCategory_ReturnsCreated()
    {
        var category = new
        {
            categoryName = $"Books_{Guid.NewGuid():N}",
            description = "Reading materials"
        };

        var response = await _client.PostAsJsonAsync("/api/category", category);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task GetCategoryById_ReturnsCategory()
    {
        var category = new
        {
            categoryName = $"Electronics_{Guid.NewGuid():N}",
            description = "Electronic devices"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/category", category);
        createResponse.EnsureSuccessStatusCode();

        var createdCategory =
            await createResponse.Content.ReadFromJsonAsync<CategoryResponse>();

        var response = await _client.GetAsync(
            $"/api/category/{createdCategory!.CategoryId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetCategoryById_WhenNotFound_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/category/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private class CategoryResponse
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
