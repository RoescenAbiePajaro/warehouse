using Dashboard.Model;
using Dashboard.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Dashboard.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Dashboard.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        // ADD ITEM
        [HttpPost]
        public async Task<IActionResult> Add(InventoryDto dto)
        {
           if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            try
            {
                await _inventoryService.AddAsync(dto);

                return Ok(new
                {
                    message = "Inventory item added successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET ITEM
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool includeArchived = false)
        {
            var items = await _inventoryService.GetAllAsync(includeArchived);

            return Ok(items);
        }

        // UPDATE ITEM
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateInventoryDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _inventoryService.UpdateAsync(id, dto);

                return Ok(new
                {
                    message = "Inventory item updated successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ARCHIVED ITEM
        [HttpPut("{id}/archive")]
        public async Task<IActionResult> Archive(int id, [FromQuery] bool isArchived)
        {
            try
            {
                await _inventoryService.ArchivedAsync(id, isArchived);

                return Ok(new
                {
                    message = isArchived ? "Item archived successfully" : "Item unarchived successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE 
        [HttpDelete("id")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _inventoryService.DeleteAsync(id);

                return Ok(new
                {
                    message = "Inventory item deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // SEARCH ITEM 
        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery]string? itemName, 
            [FromQuery]int? categoryId, 
            [FromQuery]StatusType? status, 
            [FromQuery]bool includeArchived = false
        )
        {
            var results = await _inventoryService.SearchAsync(itemName, categoryId, status, includeArchived);
            return Ok(results);
        }
    }
}
    