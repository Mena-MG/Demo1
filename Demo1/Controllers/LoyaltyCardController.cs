
using Microsoft.AspNetCore.Mvc;
using Demo1.DTOs;
using Demo1.Models;
using Demo1.Repositories;
using System.Linq;

namespace Demo1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoyaltyCardController : ControllerBase
    {
        private readonly ILoyaltyCardRepository _loyaltyCardRepository;

        public LoyaltyCardController(ILoyaltyCardRepository loyaltyCardRepository)
        {
            _loyaltyCardRepository = loyaltyCardRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLoyaltyCards()
        {
            var loyaltyCards = await _loyaltyCardRepository.GetAllLoyaltyCardWithDetailsAsync();

            var loyaltyCardDtos = loyaltyCards
                .Where(lc => lc.Balance > 0)
                .Select(lc => new
                {
                    lc.Id,
                    lc.CardNumber,
                    lc.Balance,
                    CustomerName = lc.Customer?.Name
                })
                .OrderBy(lc => lc.CustomerName)
                .ToList();

            return Ok(loyaltyCardDtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLoyaltyCardById(int id)
        {
            var loyaltyCard = await _loyaltyCardRepository.GetByIdAsync(id);
            if (loyaltyCard == null)
            {
                return NotFound();
            }

            var loyaltyCardDto = new LoyaltyCardDto
            {
                CardNumber = loyaltyCard.CardNumber,
                Balance = loyaltyCard.Balance
            };

            return Ok(loyaltyCardDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLoyaltyCard([FromBody] LoyaltyCardDto loyaltyCardDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _loyaltyCardRepository.IsCardNumberUniqueAsync(loyaltyCardDto.CardNumber!))
            {
                return BadRequest("Card number must be unique.");
            }

            var loyaltyCard = new LoyaltyCard
            {
                CardNumber = loyaltyCardDto.CardNumber!,
                Balance = loyaltyCardDto.Balance
            };

            await _loyaltyCardRepository.AddAsync(loyaltyCard);
            await _loyaltyCardRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLoyaltyCardById), new { id = loyaltyCard.Id }, loyaltyCard);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLoyaltyCard(int id, [FromBody] LoyaltyCardDto loyaltyCardDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var loyaltyCard = await _loyaltyCardRepository.GetByIdAsync(id);
            if (loyaltyCard == null)
            {
                return NotFound();
            }

            if (loyaltyCard.CardNumber != loyaltyCardDto.CardNumber && !await _loyaltyCardRepository.IsCardNumberUniqueAsync(loyaltyCardDto.CardNumber!))
            {
                return BadRequest("Card number must be unique.");
            }

            loyaltyCard.CardNumber = loyaltyCardDto.CardNumber!;
            loyaltyCard.Balance = loyaltyCardDto.Balance;

            await _loyaltyCardRepository.UpdateAsync(loyaltyCard);
            await _loyaltyCardRepository.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLoyaltyCard(int id)
        {
            var loyaltyCard = await _loyaltyCardRepository.GetByIdAsync(id);
            if (loyaltyCard == null)
            {
                return NotFound();
            }

            await _loyaltyCardRepository.DeleteAsync(loyaltyCard);
            await _loyaltyCardRepository.SaveChangesAsync();

            return NoContent();
        }
    }
}
