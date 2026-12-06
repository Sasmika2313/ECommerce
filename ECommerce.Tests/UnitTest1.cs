
using ECommerce.Api.Data;
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

public class ECommerceDbContextTests
{
    [Fact]
    public void CanAddCategory()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ECommerceDbContext(options);

        context.Categories.Add(new Category
        {
            CategoryName = "Electronics"
        });

        context.SaveChanges();

        Assert.Equal(1, context.Categories.Count());
    }
}

public class CategoryServiceTests
{
    [Fact]
    public async Task CreateCategoryAsync_ShouldCreateCategory()
    {
        var mockRepository = new Mock<ICategoryRepository>();

        mockRepository
            .Setup(repository => repository.AddAsync(It.IsAny<Category>()))
            .Returns(Task.CompletedTask);

        var service = new CategoryService(mockRepository.Object);

        var result = await service.CreateCategoryAsync("Electronics");

        Assert.Equal("Electronics", result.CategoryName);

        mockRepository.Verify(
            repository => repository.AddAsync(
                It.Is<Category>(c => c.CategoryName == "Electronics")),
            Times.Once);
    }

    [Fact]
    public async Task CreateCategoryAsync_ShouldRejectEmptyName()
    {
        var mockRepository = new Mock<ICategoryRepository>();
        var service = new CategoryService(mockRepository.Object);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateCategoryAsync(" "));

        mockRepository.Verify(
            repository => repository.AddAsync(It.IsAny<Category>()),
            Times.Never);
    }
}
