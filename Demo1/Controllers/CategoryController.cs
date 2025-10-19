
using Microsoft.AspNetCore.Mvc;
using Demo1.DTOs;
using Demo1.Models;
using Demo1.Repositories;

namespace Demo1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoryRepository.GetAllCategoryWithDetailsAsync();

            var categoryDtos = categories.Select(c => new CategoryReadDto
            {
                Id = c.Id,
                Name = c.Name,
                TotalArtPieces = c.ArtPieces?.Count() ?? 0
            }).OrderByDescending(c => c.TotalArtPieces).ToList();

            return Ok(categoryDtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            var categoryDto = new CategoryReadDto
            {
                Id = category.Id,
                Name = category.Name,
                TotalArtPieces = category.ArtPieces?.Count() ?? 0
            };

            return Ok(categoryDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryCreateDto categoryDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var category = new Category
            {
                Name = categoryDto.Name
            };

            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveChangesAsync();

            var categoryReadDto = new CategoryReadDto
            {
                Id = category.Id,
                Name = category.Name,
                TotalArtPieces = 0
            };

            return CreatedAtAction(nameof(GetCategoryById), new { id = category.Id }, categoryReadDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryUpdateDto categoryDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            category.Name = categoryDto.Name;

            await _categoryRepository.UpdateAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            if (category.ArtPieces?.Any() == true)
            {
                return BadRequest("Category cannot be deleted because it contains art pieces.");
            }

            await _categoryRepository.DeleteAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return NoContent();
        }
    }
}
