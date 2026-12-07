using Microsoft.EntityFrameworkCore;
using ECommerce.Api.Models;

namespace ECommerce.Api.Data;

public class CategoryRepository : ICategoryRepository
{
	private readonly ECommerceDbContext _context;

	public CategoryRepository(ECommerceDbContext context)
	{
		_context = context;
	}

	public async Task<List<Category>> GetAllAsync()
	{
		return await _context.Categories.ToListAsync();
	}

	public async Task<Category?> GetByIdAsync(int id)
	{
		return await _context.Categories.FindAsync(id);
	}

	public async Task<bool> ExistsByNameAsync(
		string categoryName,
		int? excludeCategoryId = null)
	{
		return await _context.Categories.AnyAsync(c =>
			c.CategoryName == categoryName &&
			(!excludeCategoryId.HasValue ||
			 c.CategoryId != excludeCategoryId.Value));
	}

	public async Task AddAsync(Category category)
	{
		await _context.Categories.AddAsync(category);
		await _context.SaveChangesAsync();
	}

	public async Task UpdateAsync(Category category)
	{
		_context.Categories.Update(category);
		await _context.SaveChangesAsync();
	}

	public async Task DeleteAsync(Category category)
	{
		_context.Categories.Remove(category);
		await _context.SaveChangesAsync();
	}
}