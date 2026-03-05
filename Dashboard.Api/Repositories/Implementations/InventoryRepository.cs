using Dashboard.Model;
using Dashboard.Api.Data;
using Microsoft.EntityFrameworkCore;
using Dashboard.Api.Repositories.Interfaces;

namespace Dashboard.Api.Repositories.Implementations
{
	public class InventoryRepository : IInventoryRepository
	{
		private readonly DashboardApiContext _context;
		 
		public InventoryRepository(DashboardApiContext context)
		{
			_context = context;
		}

		public async Task AddAsync(InventoryItem item)
		{
			await _context.InventoryItems.AddAsync(item);
		}

		public async Task DeleteAsync(InventoryItem item)
		{
			_context.InventoryItems.Remove(item);
			await Task.CompletedTask;
		}

		public async Task <InventoryItem?> GetByIdAsync(int id)
		{
			return await _context.InventoryItems
					.Include(i => i.Category)
					.FirstOrDefaultAsync(i => i.Id == id);
		}

		public async Task <IEnumerable<InventoryItem>> GetAllAsync(bool includeArchived = false)
		{
			var query = _context.InventoryItems.Include(i => i.Category).AsQueryable();

			if (!includeArchived)
				query = query.Where(i => !i.IsArchived);

			return await query.ToListAsync();
		}

		public async Task <IEnumerable<InventoryItem>> SearchAsync(
				string? itemName = null,
				int? categoryId= null,
				StatusType? status = null,
				bool includeArchived = false
		)
		{
			var query = _context.InventoryItems.Include(i => i.Category).AsQueryable();

			if (!includeArchived)
				query = query.Where(i => !i.IsArchived);

			if (!string.IsNullOrWhiteSpace(itemName))
			{
				string lowerName = itemName.ToLower();
				query = query.Where(i => i.ItemName.ToLower().Contains(lowerName));
			}
				
			if (categoryId.HasValue)
				query = query.Where(i => i.CategoryId == categoryId.Value);

			if (status.HasValue)
			{
				switch(status.Value)
				{
					case StatusType.Available:
                        query = query.Where(i => !i.IsArchived && i.TotalQuantity > i.MinStockLevel);
                        break;
                    case StatusType.LowStock:
                        query = query.Where(i => !i.IsArchived && i.TotalQuantity <= i.MinStockLevel);
                        break;
                    case StatusType.Archived:
                        query = query.Where(i => i.IsArchived);
                        break;
				}
			}
			return await query.ToListAsync();
		}

		public async Task SaveAsync()
		{
			await _context.SaveChangesAsync();
		}
	}
}