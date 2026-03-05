using Dashboard.Model;

namespace Dashboard.Api.Repositories.Interfaces
{
	public interface ICategoryRepository
	{
		Task AddAsync(Category category);

		Task DeleteAsync(Category Category);

		Task<Category?> GetByIdAsync(int id);
		
		Task<Category?> GetByIdWithItemsAsync(int id);

		Task <IEnumerable<Category>> GetAllAsync();
		
		Task <IEnumerable<Category>> GetAllWithItemsAsync();

		Task<bool> ExistsByIdAsync(int id);

		Task<bool> ExistsByNameAsync(string name, int? exludedId = null);

		Task SaveAsync();
	}
}