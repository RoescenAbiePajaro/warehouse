using Dashboard.Model;

namespace Dashboard.Api.DTOs
{
	public class InventoryResponseDto
	{
		public int Id { get; set; }
		public string ItemName { get; set; } = string.Empty;
		public string CategoryName { get; set; } = string.Empty;
		public string? Description { get; set; }
		public int TotalQuantity { get; set; }
		public int MinStockLevel { get; set; }
		public string Unit { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
		public bool IsArchived { get; set; }
		public DateTime CreatedAt { get; set; }
	}
}