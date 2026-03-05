using Dashboard.Model;
using Dashboard.Api.Data;
using Microsoft.EntityFrameworkCore;
using Dashboard.Api.Repositories.Interfaces;

namespace Dashboard.Api.Repositories.Implementations
{
	public class CategoryRepository : ICategoryRepository
	{
		private readonly DashboardApiContext _context;

		public CategoryRepository(DashboardApiContext context)
		{
			_context = context;
		}

		public async Task<bool> ExistsByNameAsync(string name, int? excludedId = null)
		{
			return await _context.Categories
					.AnyAsync(c => c.CategoryName == name &&
							(excludedId == null || c.Id != excludedId));
		}

		public async Task <bool> ExistsByIdAsync(int id)
		{
			return await _context.Categories.AnyAsync(c => c.Id == id);
		}

		public async Task <Category?> GetByIdAsync(int id)
		{
			return await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
		}

		public async Task <Category?> GetByIdWithItemsAsync(int id)
		{
			return await _context.Categories
					.Include(c => c.InventoryItems)
					.FirstOrDefaultAsync(c => c.Id == id);
		}

		public async Task AddAsync(Category category)
		{
			await _context.Categories.AddAsync(category);
		}

		public async Task DeleteAsync(Category category)
		{
			_context.Categories.Remove(category);
			await Task.CompletedTask;
		}

		public async Task <IEnumerable<Category>> GetAllAsync()
		{
			return await _context.Categories.ToListAsync();
		}

		public async Task <IEnumerable<Category>> GetAllWithItemsAsync()
		{
			return await _context.Categories
					.Include(c => c.InventoryItems).ToListAsync();
		}

		public async Task SaveAsync()
		{
			await _context.SaveChangesAsync();
		}
	}
}