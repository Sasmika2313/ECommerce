
using ECommerce.Api.Data;
using ECommerce.Api.DTOs;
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
            .Setup(r => r.ExistsByNameAsync("Electronics", null))
            .ReturnsAsync(false);

        mockRepository
            .Setup(r => r.AddAsync(It.IsAny<Category>()))
            .Returns(Task.CompletedTask);

        var service = new CategoryService(mockRepository.Object);

        var result = await service.CreateCategoryAsync(
            new CategoryCreateDto
            {
                CategoryName = "Electronics",
                Description = "Electronic devices"
            });

        Assert.Equal("Electronics", result.CategoryName);
        Assert.Equal("Electronic devices", result.Description);
        Assert.True(result.IsActive);

        mockRepository.Verify(
            r => r.AddAsync(It.IsAny<Category>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateCategoryAsync_ShouldRejectEmptyName()
    {
        var mockRepository = new Mock<ICategoryRepository>();
        var service = new CategoryService(mockRepository.Object);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateCategoryAsync(
                new CategoryCreateDto
                {
                    CategoryName = "",
                    Description = "Test"
                }));

        mockRepository.Verify(
            r => r.AddAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateCategoryAsync_ShouldRejectDuplicateName()
    {
        var mockRepository = new Mock<ICategoryRepository>();

        mockRepository
            .Setup(r => r.ExistsByNameAsync("Electronics", null))
            .ReturnsAsync(true);

        var service = new CategoryService(mockRepository.Object);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateCategoryAsync(
                new CategoryCreateDto
                {
                    CategoryName = "Electronics",
                    Description = "Test"
                }));

        mockRepository.Verify(
            r => r.AddAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAllCategoriesAsync_ShouldReturnCategories()
    {
        var mockRepository = new Mock<ICategoryRepository>();

        mockRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Category>
            {
                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                },
                new Category
                {
                    CategoryId = 2,
                    CategoryName = "Clothing"
                }
            });

        var service = new CategoryService(mockRepository.Object);

        var result = await service.GetAllCategoriesAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Electronics", result[0].CategoryName);
        Assert.Equal("Clothing", result[1].CategoryName);
    }

    [Fact]
    public async Task GetCategoryByIdAsync_ShouldReturnCategory()
    {
        var mockRepository = new Mock<ICategoryRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            });

        var service = new CategoryService(mockRepository.Object);

        var result = await service.GetCategoryByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Electronics", result.CategoryName);
    }

    [Fact]
    public async Task GetCategoryByIdAsync_ShouldReturnNullWhenNotFound()
    {
        var mockRepository = new Mock<ICategoryRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Category?)null);

        var service = new CategoryService(mockRepository.Object);

        var result = await service.GetCategoryByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateCategoryAsync_ShouldUpdateCategory()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics",
            Description = "Old description"
        };

        var mockRepository = new Mock<ICategoryRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        mockRepository
            .Setup(r => r.ExistsByNameAsync("Gadgets", 1))
            .ReturnsAsync(false);

        mockRepository
            .Setup(r => r.UpdateAsync(category))
            .Returns(Task.CompletedTask);

        var service = new CategoryService(mockRepository.Object);

        var result = await service.UpdateCategoryAsync(
            1,
            new CategoryUpdateDto
            {
                CategoryName = "Gadgets",
                Description = "New description",
                IsActive = false
            });

        Assert.NotNull(result);
        Assert.Equal("Gadgets", result.CategoryName);
        Assert.Equal("New description", result.Description);
        Assert.False(result.IsActive);

        mockRepository.Verify(
            r => r.UpdateAsync(category),
            Times.Once);
    }

    [Fact]
    public async Task UpdateCategoryAsync_ShouldReturnNullWhenNotFound()
    {
        var mockRepository = new Mock<ICategoryRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Category?)null);

        var service = new CategoryService(mockRepository.Object);

        var result = await service.UpdateCategoryAsync(
            99,
            new CategoryUpdateDto
            {
                CategoryName = "Test",
                Description = "Test",
                IsActive = true
            });

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateCategoryAsync_ShouldRejectDuplicateName()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        var mockRepository = new Mock<ICategoryRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        mockRepository
            .Setup(r => r.ExistsByNameAsync("Clothing", 1))
            .ReturnsAsync(true);

        var service = new CategoryService(mockRepository.Object);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.UpdateCategoryAsync(
                1,
                new CategoryUpdateDto
                {
                    CategoryName = "Clothing",
                    Description = "Test",
                    IsActive = true
                }));

        mockRepository.Verify(
            r => r.UpdateAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteCategoryAsync_ShouldDeleteCategory()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        var mockRepository = new Mock<ICategoryRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        mockRepository
            .Setup(r => r.DeleteAsync(category))
            .Returns(Task.CompletedTask);

        var service = new CategoryService(mockRepository.Object);

        var result = await service.DeleteCategoryAsync(1);

        Assert.True(result);

        mockRepository.Verify(
            r => r.DeleteAsync(category),
            Times.Once);
    }

    [Fact]
    public async Task DeleteCategoryAsync_ShouldReturnFalseWhenNotFound()
    {
        var mockRepository = new Mock<ICategoryRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Category?)null);

        var service = new CategoryService(mockRepository.Object);

        var result = await service.DeleteCategoryAsync(99);

        Assert.False(result);

        mockRepository.Verify(
            r => r.DeleteAsync(It.IsAny<Category>()),
            Times.Never);
    }
}

public class ProductServiceTests
{
    private static Product CreateTestProduct()
    {
        return new Product
        {
            ProductId = 1,
            ProductName = "Wireless Mouse",
            Description = "Bluetooth wireless mouse",
            Price = 599,
            Stock = 25,
            IsActive = true,
            CategoryId = 2,
            Category = new Category
            {
                CategoryId = 2,
                CategoryName = "Electronics"
            }
        };
    }

    [Fact]
    public async Task CreateProductAsync_ShouldCreateProduct()
    {
        var mockRepository = new Mock<IProductRepository>();
        var product = CreateTestProduct();

        mockRepository
            .Setup(r => r.CategoryExistsAsync(2))
            .ReturnsAsync(true);

        mockRepository
            .Setup(r => r.AddAsync(It.IsAny<Product>()))
            .Callback<Product>(p =>
            {
                p.ProductId = 1;
                p.Category = product.Category;
            })
            .Returns(Task.CompletedTask);

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        var service = new ProductService(mockRepository.Object);

        var result = await service.CreateProductAsync(
            new ProductCreateDto
            {
                ProductName = "Wireless Mouse",
                Description = "Bluetooth wireless mouse",
                Price = 599,
                Stock = 25,
                CategoryId = 2
            });

        Assert.Equal("Wireless Mouse", result.ProductName);
        Assert.Equal(599, result.Price);
        Assert.Equal(25, result.Stock);
        Assert.Equal("Electronics", result.CategoryName);
        Assert.True(result.IsActive);

        mockRepository.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateProductAsync_ShouldReturnAllProducts()
    {
        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Product>
            {
                CreateTestProduct(),
                new Product
                {
                    ProductId = 2,
                    ProductName = "Keyboard",
                    Price = 999,
                    Stock = 10,
                    CategoryId = 2,
                    Category = new Category
                    {
                        CategoryId = 2,
                        CategoryName = "Electronics"
                    }
                }
            });

        var service = new ProductService(mockRepository.Object);

        var result = await service.GetAllProductsAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Wireless Mouse", result[0].ProductName);
        Assert.Equal("Electronics", result[0].CategoryName);
        Assert.Equal("Keyboard", result[1].ProductName);
    }

    [Fact]
    public async Task GetProductByIdAsync_ShouldReturnProduct()
    {
        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(CreateTestProduct());

        var service = new ProductService(mockRepository.Object);

        var result = await service.GetProductByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Wireless Mouse", result.ProductName);
        Assert.Equal("Electronics", result.CategoryName);
    }

    [Fact]
    public async Task GetProductByIdAsync_ShouldReturnNullWhenNotFound()
    {
        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Product?)null);

        var service = new ProductService(mockRepository.Object);

        var result = await service.GetProductByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateProductAsync_ShouldUpdateProduct()
    {
        var product = CreateTestProduct();

        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        mockRepository
            .Setup(r => r.CategoryExistsAsync(2))
            .ReturnsAsync(true);

        mockRepository
            .Setup(r => r.UpdateAsync(product))
            .Returns(Task.CompletedTask);

        var service = new ProductService(mockRepository.Object);

        var result = await service.UpdateProductAsync(
            1,
            new ProductUpdateDto
            {
                ProductName = "Wireless Mouse Pro",
                Description = "Rechargeable Bluetooth mouse",
                Price = 799,
                Stock = 30,
                CategoryId = 2,
                IsActive = true
            });

        Assert.NotNull(result);
        Assert.Equal("Wireless Mouse Pro", result.ProductName);
        Assert.Equal(799, result.Price);
        Assert.Equal(30, result.Stock);
        Assert.Equal("Electronics", result.CategoryName);

        mockRepository.Verify(
            r => r.UpdateAsync(product),
            Times.Once);
    }

    [Fact]
    public async Task UpdateProductAsync_ShouldReturnNullWhenNotFound()
    {
        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Product?)null);

        var service = new ProductService(mockRepository.Object);

        var result = await service.UpdateProductAsync(
            99,
            new ProductUpdateDto
            {
                ProductName = "Test",
                Description = "Test",
                Price = 100,
                Stock = 5,
                CategoryId = 2,
                IsActive = true
            });

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteProductAsync_ShouldDeleteProduct()
    {
        var product = CreateTestProduct();

        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        mockRepository
            .Setup(r => r.DeleteAsync(product))
            .Returns(Task.CompletedTask);

        var service = new ProductService(mockRepository.Object);

        var result = await service.DeleteProductAsync(1);

        Assert.True(result);

        mockRepository.Verify(
            r => r.DeleteAsync(product),
            Times.Once);
    }

    [Fact]
    public async Task DeleteProductAsync_ShouldReturnFalseWhenNotFound()
    {
        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Product?)null);

        var service = new ProductService(mockRepository.Object);

        var result = await service.DeleteProductAsync(99);

        Assert.False(result);

        mockRepository.Verify(
            r => r.DeleteAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateProductAsync_ShouldRejectEmptyName()
    {
        var mockRepository = new Mock<IProductRepository>();
        var service = new ProductService(mockRepository.Object);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateProductAsync(
                new ProductCreateDto
                {
                    ProductName = "",
                    Description = "Test",
                    Price = 100,
                    Stock = 5,
                    CategoryId = 2
                }));

        mockRepository.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateProductAsync_ShouldRejectInvalidPrice()
    {
        var mockRepository = new Mock<IProductRepository>();
        var service = new ProductService(mockRepository.Object);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateProductAsync(
                new ProductCreateDto
                {
                    ProductName = "Test Product",
                    Description = "Test",
                    Price = 0,
                    Stock = 5,
                    CategoryId = 2
                }));

        mockRepository.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateProductAsync_ShouldRejectNegativeStock()
    {
        var mockRepository = new Mock<IProductRepository>();
        var service = new ProductService(mockRepository.Object);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateProductAsync(
                new ProductCreateDto
                {
                    ProductName = "Test Product",
                    Description = "Test",
                    Price = 100,
                    Stock = -1,
                    CategoryId = 2
                }));

        mockRepository.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateProductAsync_ShouldRejectInvalidCategory()
    {
        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(r => r.CategoryExistsAsync(99))
            .ReturnsAsync(false);

        var service = new ProductService(mockRepository.Object);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateProductAsync(
                new ProductCreateDto
                {
                    ProductName = "Test Product",
                    Description = "Test",
                    Price = 100,
                    Stock = 5,
                    CategoryId = 99
                }));

        mockRepository.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Never);
    }
}
