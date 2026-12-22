
using Microsoft.AspNetCore.Mvc;

using SmartExpenseAI.Application.DTO.Caategories;
using SmartExpenseAI.Application.Interface;
using SmartExpenseAI.Domain.Entities;

namespace SmartExpenseAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    /// <summary>
    /// Provides HTTP endpoints for retrieving and creating expense categories.
    /// Each category is associated with a user and can contain a name,
    /// description, transaction type, and active/default status.
    /// </summary>
    public class CategoriesController : ControllerBase
    {
        // The controller depends on an ICategoryRepository to perform data operations.
        private readonly ICategoryRepository _categoryRepository;

        // Temporary development user.
        // JWT authentication will replace this later.
        private const int UserId = 1;

        // Initializes a new instance of the CategoriesController class with the specified repository.
        public CategoriesController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // GET: api/Categories
        [HttpGet]
        /// <summary>
        /// Retrieves all categories for the current user.
        /// </summary>
        /// <returns>A list of categories.</returns>
        public async Task<IActionResult> GetAllCategories()
        {
            var categories =
                await _categoryRepository.GetAllAsync(UserId);

            var response = categories.Select(category =>
                new CategoryResponseDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    Description = category.Description,
                    Type = category.Type,
                    IsDefault = category.IsDefault,
                    IsActive = category.IsActive
                });

            return Ok(response);
        }

        // GET: api/Categories/{id}
        [HttpGet("{id}")]
        /// <summary>           
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category =
                await _categoryRepository.GetByIdAsync(id, UserId);

            if (category == null)
            {
                return NotFound(new
                {
                    message = "Category not found."
                });
            }

            var response = new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Type = category.Type,
                IsDefault = category.IsDefault,
                IsActive = category.IsActive
            };

            return Ok(response);
        }

        // POST: api/Categories
        [HttpPost]
        public async Task<IActionResult> CreateCategory(
            [FromBody] CreateCategoryDto dto)
        {
            var category = new Category
            {
                UserId = UserId,
                Name = dto.Name,
                Description = dto.Description,
                Type = dto.Type,
                IsDefault = false,
                IsActive = true
            };

            var createdCategory =
                await _categoryRepository.AddAsync(category);

            var response = new CategoryResponseDto
            {
                Id = createdCategory.Id,
                Name = createdCategory.Name,
                Description = createdCategory.Description,
                Type = createdCategory.Type,
                IsDefault = createdCategory.IsDefault,
                IsActive = createdCategory.IsActive
            };

            return CreatedAtAction(
                nameof(GetCategoryById),
                new { id = createdCategory.Id },
                response);
        }

        // PUT: api/Categories/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(
            int id,
            [FromBody] CreateCategoryDto dto)
        {
            var category =
                await _categoryRepository.GetByIdAsync(id, UserId);

            if (category == null)
            {
                return NotFound(new
                {
                    message = "Category not found."
                });
            }

            category.Name = dto.Name;
            category.Description = dto.Description;
            category.Type = dto.Type;

            await _categoryRepository.UpdateAsync(category);

            return NoContent();
        }

        // DELETE: api/Categories/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category =
                await _categoryRepository.GetByIdAsync(id, UserId);

            if (category == null)
            {
                return NotFound(new
                {
                    message = "Category not found."
                });
            }

            if (category.IsDefault)
            {
                return BadRequest(new
                {
                    message = "Default categories cannot be deleted."
                });
            }

            await _categoryRepository.DeleteAsync(category);

            return Ok(new
            {
                message = "Category deleted successfully."
            });
        }
    }
}
