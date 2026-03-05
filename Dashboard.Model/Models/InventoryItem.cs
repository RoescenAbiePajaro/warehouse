using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Dashboard.Model
{
    public class InventoryItem
    {
        public int Id { get; set; }   

        [Required(ErrorMessage = "Item name is required.")]
        [StringLength(100)]
        public string ItemName { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        [StringLength(255)]
        public string? Description { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int TotalQuantity { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int MinStockLevel { get; set; }

        [Required]
        public UnitType Unit { get; set; }

        public bool IsArchived { get; set; } = false;

        public StatusType Status
        {
            get
            {
                if (IsArchived)
                    return StatusType.Archived;

                if (TotalQuantity <= MinStockLevel)
                    return StatusType.LowStock;

                return StatusType.Available;
            }
        }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum UnitType 
    {
        pcs,
        prs,
        kg,
        liters,
        boxes,
        sets,
        yards
    }
    public enum StatusType
    {
        Available,
        LowStock,
        Archived
    }
}
