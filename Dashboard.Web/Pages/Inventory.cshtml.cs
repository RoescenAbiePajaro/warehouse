

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;

namespace Dashboard.Web.Pages
{
    public class InventoryModel : PageModel
    {
        public void OnGet()
        {
            // Page initialization logic
            ViewData["Title"] = "Inventory Management";
        }

        public IActionResult OnGetSearchItems(string searchTerm = "", string category = "", string status = "")
        {
            // TODO: Implement actual database search logic
            var items = new List<InventoryItem>
            {
                new InventoryItem 
                { 
                    ItemCode = "INV001", 
                    Name = "Office Chair", 
                    Category = "Furniture", 
                    TotalQuantity = 50, 
                    AvailableQuantity = 45, 
                    Unit = "pcs", 
                    Status = "Available" 
                },
                new InventoryItem 
                { 
                    ItemCode = "INV002", 
                    Name = "Laptop Computer", 
                    Category = "Electronics", 
                    TotalQuantity = 20, 
                    AvailableQuantity = 5, 
                    Unit = "units", 
                    Status = "Low Stock" 
                },
                new InventoryItem 
                { 
                    ItemCode = "INV003", 
                    Name = "Printer Paper", 
                    Category = "Supplies", 
                    TotalQuantity = 100, 
                    AvailableQuantity = 100, 
                    Unit = "reams", 
                    Status = "Available" 
                }
            };

            // Apply filters
            if (!string.IsNullOrEmpty(searchTerm))
            {
                items = items.Where(i => 
                    i.Name.Contains(searchTerm, System.StringComparison.OrdinalIgnoreCase) ||
                    i.ItemCode.Contains(searchTerm, System.StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            if (!string.IsNullOrEmpty(category))
            {
                items = items.Where(i => i.Category == category).ToList();
            }

            if (!string.IsNullOrEmpty(status))
            {
                items = items.Where(i => i.Status == status).ToList();
            }

            return new JsonResult(items);
        }

        public IActionResult OnPostAddItem([FromBody] InventoryItem item)
        {
            // TODO: Implement actual database insertion logic
            if (ModelState.IsValid)
            {
                // Add item to database
                return new JsonResult(new { success = true, message = "Item added successfully" });
            }

            return new JsonResult(new { success = false, message = "Invalid item data" });
        }

        public IActionResult OnPostUpdateItem([FromBody] InventoryItem item)
        {
            // TODO: Implement actual database update logic
            if (ModelState.IsValid)
            {
                // Update item in database
                return new JsonResult(new { success = true, message = "Item updated successfully" });
            }

            return new JsonResult(new { success = false, message = "Invalid item data" });
        }

        public IActionResult OnPostDeleteItem(string itemCode)
        {
            // TODO: Implement actual database deletion logic
            if (!string.IsNullOrEmpty(itemCode))
            {
                // Delete item from database
                return new JsonResult(new { success = true, message = "Item deleted successfully" });
            }

            return new JsonResult(new { success = false, message = "Invalid item code" });
        }

        public IActionResult OnGetCategories()
        {
            // TODO: Implement actual database categories retrieval
            var categories = new List<string>
            {
                "Furniture",
                "Electronics", 
                "Supplies",
                "Tools",
                "Materials"
            };

            return new JsonResult(categories);
        }
    }

    public class InventoryItem
    {
        public string ItemCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal? UnitPrice { get; set; }
        public string? Location { get; set; }
    }
}