using Dashboard.Model;

namespace Dashboard.Api.DTOs
{
	public class UpdateInventoryDto
	{
		public string? ItemName { get; set; } = string.Empty;
		public int? CategoryId { get; set; }
		public string? Description { get; set; }
		public int? TotalQuantity { get; set; }
		public int? MinStockLevel { get; set; }
		public string? Unit { get; set; } = string.Empty;
		public bool IsArchived { get; set; }
	}
}