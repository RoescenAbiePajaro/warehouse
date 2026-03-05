using Dashboard.Model;

namespace Dashboard.Api.DTOs
{
	public class InventoryDto
	{
		public required string ItemName { get; set; }
		public required int CategoryId { get; set; }
		public string? Description { get; set; }
		public required int TotalQuantity { get; set; }
		public required int MinStockLevel { get; set; }
		public required UnitType Unit { get; set; }
	}
}