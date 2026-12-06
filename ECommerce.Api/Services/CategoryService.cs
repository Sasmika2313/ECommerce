
using ECommerce.Api.Data;
using ECommerce.Api.Models;

namespace ECommerce.Api.Services;

public class CategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<Category> CreateCategoryAsync(string categoryName)
    {
        if (string.IsNullOrWhiteSpace(categoryName))
        {
            throw new ArgumentException("Category name cannot be empty.");
        }

        var category = new Category
        {
            CategoryName = categoryName.Trim()
        };

        await _repository.AddAsync(category);

        return category;
    }
}
