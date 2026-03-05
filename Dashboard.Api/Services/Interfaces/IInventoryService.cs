using Dashboard.Model;
using Dashboard.Api.DTOs;

namespace Dashboard.Api.Services.Interfaces
{
	public interface IInventoryService
	{
		Task AddAsync(InventoryDto dto);

		Task<IEnumerable<InventoryResponseDto>> GetAllAsync(bool includeArchived = false);

		Task<IEnumerable<InventoryResponseDto>> SearchAsync(
				string? itemName = null,
				int? categoryId = null,
				StatusType? status = null,
				bool includeArchived = false
		);

		Task UpdateAsync(int id, UpdateInventoryDto dto);

		Task ArchivedAsync(int id, bool isArchived);

		Task DeleteAsync(int id);
	}
}