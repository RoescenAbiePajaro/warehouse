using Dashboard.Model;

namespace Dashboard.Api.Repositories.Interfaces
{
	public interface IInventoryRepository
	{
		Task AddAsync(InventoryItem item);

		Task DeleteAsync(InventoryItem item);

		Task <InventoryItem> GetByIdAsync(int id);

		Task <IEnumerable<InventoryItem>> GetAllAsync(bool includeArchived = false);

		Task <IEnumerable<InventoryItem>> SearchAsync(
				string? itemName = null,
				int? categoryId = null,
				StatusType? status = null,
				bool includeArchived = false
		);

		Task SaveAsync();
	}
}