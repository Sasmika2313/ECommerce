using ECommerce.Api.Models;

namespace ECommerce.Api.Data;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(int id);

    Task<bool> ExistsByNameAsync(string categoryName, int? excludeCategoryId = null);

    Task AddAsync(Category category);

    Task UpdateAsync(Category category);

    Task DeleteAsync(Category category);
}