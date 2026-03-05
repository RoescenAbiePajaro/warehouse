using Dashboard.Model;
using Dashboard.Api.Data;
using Dashboard.Api.DTOs;
using Dashboard.Api.Services.Interfaces;
using Dashboard.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dashboard.Api.Services.Implementations
{
	public class CategoryService : ICategoryService
	{
		private readonly ICategoryRepository _categoryRepository;

		public CategoryService(ICategoryRepository categoryRepository)
		{
			_categoryRepository = categoryRepository;
		}

		// ADD CATEGORY
		public async Task AddAsync(CategoryDto dto)
		{
			bool exists = await _categoryRepository.ExistsByNameAsync(dto.CategoryName, null);

			if (exists)
				throw new Exception("Category already exist");

			var category = new Category
			{
				CategoryName = dto.CategoryName,
				CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
			};

			await _categoryRepository.AddAsync(category);
			await _categoryRepository.SaveAsync();
		}

		// UPDATE CATEGORY
		public async Task UpdateAsync(int id, UpdateCategoryDto dto)
		{
			var category = await _categoryRepository.GetByIdAsync(id);

			if (category == null)
				throw new Exception("Category not found");

			bool nameExists = await _categoryRepository
					.ExistsByNameAsync(dto.CategoryName, id);

			if (nameExists)
				throw new Exception("Category already exists");

			category.CategoryName = dto.CategoryName;
			category.UpdatedAt = DateTime.UtcNow;

			await _categoryRepository.SaveAsync();
		}


		// GET ALL CATEGORIES WITH ITEMS
		public async Task<IEnumerable<CategoryResponseDto>> GetAllWithItemsAsync()
		{
			var categories = await _categoryRepository.GetAllWithItemsAsync();

			return categories.Select(c => new CategoryResponseDto
			{
				Id = c.Id,
				CategoryName = c.CategoryName,

				InventoryItems = c.InventoryItems
					.Select(i => new InventoryItemsSummaryDto
				{
					Id = i.Id,
					ItemName = i.ItemName,
					TotalQuantity = i.TotalQuantity
				})
				.ToList()
			});
		}

		// GET ALL CATEGORIES
		public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
		{
			var categories = await _categoryRepository.GetAllAsync();
			
			return categories.Select(c => new CategoryResponseDto
					{
						Id = c.Id,
						CategoryName = c.CategoryName,
						InventoryItems = new List<InventoryItemsSummaryDto>()
					});
		}

		// DELETE CATEGORY
		public async Task DeleteAsync(int id)
		{
			var category = await _categoryRepository.GetByIdWithItemsAsync(id);

			if (category == null)
				throw new Exception("Category not found");

			if (category.InventoryItems.Any())
				throw new Exception("Cannot delete category with inventory items");	

			await _categoryRepository.DeleteAsync(category);
			await _categoryRepository.SaveAsync();
		}
	}
}