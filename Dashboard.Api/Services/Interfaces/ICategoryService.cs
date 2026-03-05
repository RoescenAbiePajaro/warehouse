using Dashboard.Model;
using Dashboard.Api.DTOs;

namespace Dashboard.Api.Services.Interfaces
{
	public interface ICategoryService
	{
		Task AddAsync(CategoryDto dto);

		Task<IEnumerable<CategoryResponseDto>> GetAllAsync();

		Task<IEnumerable<CategoryResponseDto>> GetAllWithItemsAsync();

		Task UpdateAsync(int id, UpdateCategoryDto dto);

		Task DeleteAsync(int id);
	}
}