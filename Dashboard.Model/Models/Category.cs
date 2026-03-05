using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Dashboard.Model
{
    public class Category
    {
        public int Id { get; set; }   

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = null!;

        public ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
