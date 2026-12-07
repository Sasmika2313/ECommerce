using ECommerce.Api.Data;
using ECommerce.Api.DTOs;
using ECommerce.Api.Models;

namespace ECommerce.Api.Services;

public class CategoryService
{
	private readonly ICategoryRepository _repository;

	public CategoryService(ICategoryRepository repository)
	{
		_repository = repository;
	}

	public async Task<List<CategoryResponseDto>> GetAllCategoriesAsync()
	{
		var categories = await _repository.GetAllAsync();

		return categories.Select(c => MapToDto(c)).ToList();
	}

	public async Task<CategoryResponseDto?> GetCategoryByIdAsync(int id)
	{
		var category = await _repository.GetByIdAsync(id);

		return category == null ? null : MapToDto(category);
	}

	public async Task<CategoryResponseDto> CreateCategoryAsync(
		CategoryCreateDto dto)
	{
		ValidateCategory(dto.CategoryName, dto.Description);

		string name = dto.CategoryName.Trim();

		if (await _repository.ExistsByNameAsync(name))
		{
			throw new ArgumentException("Category name already exists.");
		}

		var category = new Category
		{
			CategoryName = name,
			Description = dto.Description.Trim(),
			IsActive = true
		};

		await _repository.AddAsync(category);

		return MapToDto(category);
	}

	public async Task<CategoryResponseDto?> UpdateCategoryAsync(
		int id,
		CategoryUpdateDto dto)
	{
		var category = await _repository.GetByIdAsync(id);

		if (category == null)
		{
			return null;
		}

		ValidateCategory(dto.CategoryName, dto.Description);

		string name = dto.CategoryName.Trim();

		if (await _repository.ExistsByNameAsync(name, id))
		{
			throw new ArgumentException("Category name already exists.");
		}

		category.CategoryName = name;
		category.Description = dto.Description.Trim();
		category.IsActive = dto.IsActive;

		await _repository.UpdateAsync(category);

		return MapToDto(category);
	}

	public async Task<bool> DeleteCategoryAsync(int id)
	{
		var category = await _repository.GetByIdAsync(id);

		if (category == null)
		{
			return false;
		}

		await _repository.DeleteAsync(category);

		return true;
	}

	private static void ValidateCategory(string name, string description)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentException("Category name cannot be empty.");
		}

		if (name.Trim().Length > 100)
		{
			throw new ArgumentException("Category name cannot exceed 100 characters.");
		}

		if (description == null || description.Trim().Length > 500)
		{
			throw new ArgumentException("Description cannot exceed 500 characters.");
		}
	}

	private static CategoryResponseDto MapToDto(Category category)
	{
		return new CategoryResponseDto
		{
			CategoryId = category.CategoryId,
			CategoryName = category.CategoryName,
			Description = category.Description,
			IsActive = category.IsActive
		};
	}
}