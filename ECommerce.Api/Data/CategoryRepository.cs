
using ECommerce.Api.Models;

namespace ECommerce.Api.Data;

public class CategoryRepository : ICategoryRepository
{
	private readonly ECommerceDbContext _context;

	public CategoryRepository(ECommerceDbContext context)
	{
		_context = context;
	}

	public async Task AddAsync(Category category)
	{
		await _context.Categories.AddAsync(category);
		await _context.SaveChangesAsync();
	}
}

