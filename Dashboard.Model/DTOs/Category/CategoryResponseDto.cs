using Dashboard.Model;

namespace Dashboard.Api.DTOs
{
	public class CategoryResponseDto
	{
		public int Id { get; set; }
		public string CategoryName { get; set; } = string.Empty;
		public List <InventoryItemsSummaryDto> InventoryItems { get; set; } = new();
	}

	public class InventoryItemsSummaryDto
	{
		public int Id { get; set; }
		public string ItemName { get; set; } = string.Empty;
		public int TotalQuantity { get; set; }
	}
}