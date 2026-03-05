using Dashboard.Model;
using Dashboard.Api.Data;
using Dashboard.Api.DTOs;
using Dashboard.Api.Services.Interfaces;
using Dashboard.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dashboard.Api.Services.Implementations
{
	public class InventoryService : IInventoryService
	{
		private readonly IInventoryRepository _inventoryRepository;
		private readonly ICategoryRepository _categoryRepository;

		public InventoryService(
			IInventoryRepository inventoryRepository,
			ICategoryRepository categoryRepository)
		{
			_inventoryRepository = inventoryRepository;
			_categoryRepository = categoryRepository;
		}

		// ADD ITEM
		public async Task AddAsync(InventoryDto dto)
		{
			bool categoryExist = await _categoryRepository.ExistsByIdAsync(dto.CategoryId);

			if (!categoryExist)
				throw new Exception("Category does not exist");

			var item = new InventoryItem
			{
				ItemName = dto.ItemName,
				CategoryId = dto.CategoryId,
				Description = dto.Description,
				TotalQuantity = dto.TotalQuantity,
				MinStockLevel = dto.MinStockLevel,
				Unit = dto.Unit,
				CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
			};

			await _inventoryRepository.AddAsync(item);
			await _inventoryRepository.SaveAsync();
		}

		// GET ALL ITEM
		public async Task<IEnumerable<InventoryResponseDto>> GetAllAsync(bool includeArchived = false)
		{
			var items = await _inventoryRepository.GetAllAsync(includeArchived);

			return items.Select(i => new InventoryResponseDto
                {
                    Id = i.Id,
                    ItemName = i.ItemName,
                    CategoryName = i.Category.CategoryName,
                    Description = i.Description,
                    TotalQuantity = i.TotalQuantity,
                    MinStockLevel = i.MinStockLevel,
                    Unit = i.Unit.ToString(),
                    Status = i.Status.ToString(),
                    IsArchived = i.IsArchived,
                    CreatedAt = i.CreatedAt
                });
		}

		// UPDATE ITEM
		public async Task UpdateAsync(int id, UpdateInventoryDto dto)
		{
			var item = await _inventoryRepository.GetByIdAsync(id);

				if (item == null)
					throw new Exception("Inventory item not found");
			
			// FIELDS
			if (dto.CategoryId.HasValue)
			{
				bool categoryExist = await _categoryRepository.ExistsByIdAsync(dto.CategoryId.Value);

				if (!categoryExist)
					throw new Exception("Category does not exist");

				item.CategoryId = dto.CategoryId.Value;
			}
			
			if (!string.IsNullOrEmpty(dto.ItemName))
				item.ItemName = dto.ItemName;

			if (!string.IsNullOrEmpty(dto.Description))
				item.Description = dto.Description;

			if (dto.TotalQuantity.HasValue)
				item.TotalQuantity = dto.TotalQuantity.Value;

			if (dto.MinStockLevel.HasValue)
				item.MinStockLevel = dto.MinStockLevel.Value;

			if (!string.IsNullOrEmpty(dto.Unit))
			{
				if (Enum.TryParse<UnitType>(dto.Unit, out var unit))
				{
				item.Unit = unit;
				}
			}

				item.UpdatedAt = DateTime.UtcNow;
			
				await _inventoryRepository.SaveAsync();
		}

		// ARCHIVED ITEM
		public async Task ArchivedAsync(int id, bool IsArchived)
		{
			var item = await _inventoryRepository.GetByIdAsync(id);

				if (item == null)
					throw new Exception("Inventory item not found");
			
			item.IsArchived = IsArchived;
			item.UpdatedAt = DateTime.UtcNow;
			
				await _inventoryRepository.SaveAsync();
		}

		// DELETE ITEM
		public async Task DeleteAsync(int id)
		{
			var item = await _inventoryRepository.GetByIdAsync(id);

			if (item == null)
				throw new Exception("Inventory item not found");
			
			if (!item.IsArchived)
				throw new Exception("Cannot delete an active item, Archive it first");

			await _inventoryRepository.DeleteAsync(item);
			await _inventoryRepository.SaveAsync();
		}

		// SEARCH ITEM
		public async Task<IEnumerable<InventoryResponseDto>> SearchAsync(
				string? itemName = null,
				int? categoryId = null,
				StatusType? status = null,
				bool includeArchived = false
		)
		{
			var items = await _inventoryRepository.SearchAsync(itemName, categoryId, status, includeArchived);

			return items.Select(i => new InventoryResponseDto
			{
				Id = i.Id,
				ItemName = i.ItemName,
				CategoryName = i.Category.CategoryName,
				Description = i.Description,
				TotalQuantity = i.TotalQuantity,
				MinStockLevel = i.MinStockLevel,
				Unit = i.Unit.ToString(),
				Status = i.Status.ToString(),
				IsArchived = i.IsArchived,
				CreatedAt = i.CreatedAt
			});
		}
		
	}
}