using Microsoft.AspNetCore.Mvc;
using Demo1.DTOs;
using Demo1.Models;
using Demo1.Repositories;
using System.Linq;

namespace Demo1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtPieceController : ControllerBase
    {
        private readonly IArtPieceRepository _artPieceRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ArtPieceController(IArtPieceRepository artPieceRepository, ICategoryRepository categoryRepository)
        {
            _artPieceRepository = artPieceRepository;
            _categoryRepository = categoryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllArtPieces()
        {
            var artPieces = await _artPieceRepository.GetAllArtPiecesWithDetailsAsync();

            var artPieceDtos = artPieces.Select(ap => new ArtPieceReadDto
            {
                Id = ap.Id,
                Title = ap.Title,
                Description = ap.Description,
                Price = ap.Price,
                Customer = ap.Customer != null ? new CustomerInArtPieceReadDto
                {
                    Id = ap.Customer.Id,
                    Name = ap.Customer.Name,
                    Email = ap.Customer.Email,
                    Phone = ap.Customer.Phone
                } : null,
                Categories = ap.Categories?.Select(c => new CategoryReadDto
                {
                    Id = c.Id,
                    Name = c.Name
                }).ToList()
            }).OrderByDescending(ap => ap.Price).ToList();

            return Ok(artPieceDtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetArtPieceById(int id)
        {
            var artPiece = await _artPieceRepository.GetByIdAsync(id);
            if (artPiece == null)
            {
                return NotFound();
            }

            var artPieceDto = new ArtPieceReadDto
            {
                Id = artPiece.Id,
                Title = artPiece.Title,
                Description = artPiece.Description,
                Price = artPiece.Price
            };

            return Ok(artPieceDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateArtPiece([FromBody] ArtPieceCreateDto artPieceDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var artPiece = new ArtPiece
            {
                Title = artPieceDto.Title,
                Description = artPieceDto.Description,
                Price = artPieceDto.Price,
                CustomerId = artPieceDto.CustomerId
            };

            if (artPieceDto.CategoryIds != null && artPieceDto.CategoryIds.Any())
            {
                artPiece.Categories = new List<Category>();
                foreach (var categoryId in artPieceDto.CategoryIds)
                {
                    var category = await _categoryRepository.GetByIdAsync(categoryId);
                    if (category != null)
                    {
                        artPiece.Categories.Add(category);
                    }
                }
            }

            await _artPieceRepository.AddAsync(artPiece);
            await _artPieceRepository.SaveChangesAsync();

            var artPieceReadDto = new ArtPieceReadDto
            {
                Id = artPiece.Id,
                Title = artPiece.Title,
                Description = artPiece.Description,
                Price = artPiece.Price,
                Categories = artPiece.Categories?.Select(c => new CategoryReadDto
                {
                    Id = c.Id,
                    Name = c.Name
                }).ToList()
            };

            return CreatedAtAction(nameof(GetArtPieceById), new { id = artPiece.Id }, artPieceReadDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateArtPiece(int id, [FromBody] ArtPieceUpdateDto artPieceDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var artPiece = await _artPieceRepository.GetByIdAsync(id);
            if (artPiece == null)
            {
                return NotFound();
            }

            artPiece.Title = artPieceDto.Title;
            artPiece.Description = artPieceDto.Description;
            if (artPieceDto.Price.HasValue)
            {
                artPiece.Price = artPieceDto.Price.Value;
            }

            await _artPieceRepository.UpdateAsync(artPiece);
            await _artPieceRepository.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArtPiece(int id)
        {
            var artPiece = await _artPieceRepository.GetByIdAsync(id);
            if (artPiece == null)
            {
                return NotFound();
            }

            await _artPieceRepository.DeleteAsync(artPiece);
            await _artPieceRepository.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("category")]
        public async Task<IActionResult> GetArtPiecesByCategory()
        {
            var categories = await _artPieceRepository.GetArtPiecesByCategoryAsync();

            var result = categories.Select(c => new
            {
                CategoryName = c.Name,
                NumberOfPieces = c.ArtPieces?.Count() ?? 0,
                AveragePrice = c.ArtPieces?.Any() == true ? c.ArtPieces.Average(ap => ap.Price) : 0,
                ArtPieces = c.ArtPieces?.Select(ap => new { ap.Title, ap.Price })
            });

            return Ok(result);
        }

        [HttpGet("distinct-customers")]
        public async Task<IActionResult> GetDistinctCustomers()
        {
            var customers = await _artPieceRepository.GetDistinctCustomersAsync();
            return Ok(customers.Select(c => new { c.Id, c.Name, c.Email }));
        }

        [HttpGet("category-spending-summary")]
        public async Task<IActionResult> GetCategorySpendingSummary()
        {
            var categories = await _artPieceRepository.GetCategorySpendingSummaryAsync();

            var result = categories.Select(c => new
            {
                CategoryName = c.Name,
                TotalSalesValue = c.ArtPieces?.Sum(ap => ap.Price) ?? 0,
                ArtPieces = c.ArtPieces?.Select(ap => new
                {
                    ap.Title,
                    ap.Price,
                    CustomerName = ap.Customer?.Name,
                    LoyaltyCard = ap.Customer?.LoyaltyCard != null ? new { ap.Customer.LoyaltyCard.CardNumber, ap.Customer.LoyaltyCard.Balance } : null
                })
            })
            .OrderByDescending(c => c.TotalSalesValue)
            .ToList();

            return Ok(result);
        }
    }
}