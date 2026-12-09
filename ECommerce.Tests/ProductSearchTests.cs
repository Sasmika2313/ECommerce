
using ECommerce.Api.Data;
using ECommerce.Api.DTOs;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

public class ProductSearchTests
{
    private ECommerceDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ECommerceDbContext(options);
    }

    private async Task SeedProducts(ECommerceDbContext context)
    {
        var category = new Category
        {
            CategoryName = "Electronics",
            Description = "Electronic products"
        };

        context.Categories.Add(category);

        context.Products.AddRange(
            new Product
            {
                ProductName = "Laptop",
                Description = "Gaming laptop",
                Price = 50000,
                Stock = 10,
                Category = category,
                IsActive = true
            },
            new Product
            {
                ProductName = "Mouse",
                Description = "Wireless mouse",
                Price = 1000,
                Stock = 20,
                Category = category,
                IsActive = true
            },
            new Product
            {
                ProductName = "Keyboard",
                Description = "Mechanical keyboard",
                Price = 2000,
                Stock = 15,
                Category = category,
                IsActive = true
            },
            new Product
            {
                ProductName = "Old Monitor",
                Description = "Inactive monitor",
                Price = 10000,
                Stock = 5,
                Category = category,
                IsActive = false
            });

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task SearchAsync_FiltersByKeyword()
    {
        using var context = CreateContext();
        await SeedProducts(context);

        var repository = new ProductRepository(context);

        var result = await repository.SearchAsync(
            new ProductSearchRequestDto { Keyword = "gaming" });

        Assert.Single(result.Products);
        Assert.Equal("Laptop", result.Products[0].ProductName);
    }

    [Fact]
    public async Task SearchAsync_FiltersByPrice()
    {
        using var context = CreateContext();
        await SeedProducts(context);

        var repository = new ProductRepository(context);

        var result = await repository.SearchAsync(
            new ProductSearchRequestDto
            {
                MinPrice = 1500,
                MaxPrice = 3000
            });

        Assert.Single(result.Products);
        Assert.Equal("Keyboard", result.Products[0].ProductName);
    }

    [Fact]
    public async Task SearchAsync_SortsByPriceAscending()
    {
        using var context = CreateContext();
        await SeedProducts(context);

        var repository = new ProductRepository(context);

        var result = await repository.SearchAsync(
            new ProductSearchRequestDto
            {
                SortBy = "price",
                SortOrder = "asc"
            });

        Assert.Equal(
            new[] { "Mouse", "Keyboard", "Laptop" },
            result.Products.Select(p => p.ProductName).ToArray());
    }

    [Fact]
    public async Task SearchAsync_ReturnsOnlyRequestedPage()
    {
        using var context = CreateContext();
        await SeedProducts(context);

        var repository = new ProductRepository(context);

        var result = await repository.SearchAsync(
            new ProductSearchRequestDto
            {
                PageNumber = 2,
                PageSize = 1,
                SortBy = "price",
                SortOrder = "asc"
            });

        Assert.Single(result.Products);
        Assert.Equal("Keyboard", result.Products[0].ProductName);
        Assert.Equal(3, result.TotalCount);
    }

    [Fact]
    public async Task SearchAsync_ExcludesInactiveProducts()
    {
        using var context = CreateContext();
        await SeedProducts(context);

        var repository = new ProductRepository(context);

        var result = await repository.SearchAsync(
            new ProductSearchRequestDto());

        Assert.Equal(3, result.Products.Count);
        Assert.DoesNotContain(
            result.Products,
            p => p.ProductName == "Old Monitor");
    }
}
