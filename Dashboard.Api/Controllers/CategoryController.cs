using Dashboard.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Dashboard.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Dashboard.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // ADD CATEGORY
        [HttpPost("add")]
        public async Task<IActionResult> Add(CategoryDto dto)
        {
           try 
           {
               await _categoryService.AddAsync(dto);

               return Ok(new
               {
                   message = "Category added successfully"
               });
           } 
           catch (Exception ex)
           {
               return BadRequest(ex.Message);
           }
        }

        // UPDATE CATEGORY
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateCategoryDto dto)
        {
            try
            {
                await _categoryService.UpdateAsync(id, dto);

                return Ok(new
                {
                    message = "Category updated successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET ALL CATEGORIES WITH ITEMS
        [HttpGet("items")]
        public async Task<IActionResult> GetAllWithItems()
        {
            var categories = await _categoryService.GetAllWithItemsAsync();

            return Ok(categories);
        }

        // GET 
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoryService.GetAllAsync();

            return Ok(categories);
        }

        // DELETE 
        [HttpDelete("id")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _categoryService.DeleteAsync(id);

                return Ok(new
                {
                    message = "Category deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}