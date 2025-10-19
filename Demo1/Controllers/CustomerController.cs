
using Microsoft.AspNetCore.Mvc;
using Demo1.DTOs;
using Demo1.Models;
using Demo1.Repositories;
using System.Linq;

namespace Demo1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerController(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await _customerRepository.GetAllCustomersWithDetailsAsync();

            var customerDtos = customers.Select(c => new CustomerReadDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                TotalAmountSpent = c.ArtPieces?.Sum(ap => ap.Price) ?? 0,
                LoyaltyCard =  new LoyaltyCardDto
                {
                    CardNumber = c.LoyaltyCard.CardNumber,
                    Balance = c.LoyaltyCard.Balance
                } ,
                ArtPieces = c.ArtPieces?.Select(ap => new ArtPieceReadDto
                {
                    Id = ap.Id,
                    Title = ap.Title,
                    Description = ap.Description,
                    Price = ap.Price
                }).ToList()
            }).OrderByDescending(c => c.TotalAmountSpent).ToList();

            return Ok(customerDtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomerById(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            var customerDto = new CustomerReadDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                Phone = customer.Phone,
                TotalAmountSpent = customer.ArtPieces?.Sum(ap => ap.Price) ?? 0,
                LoyaltyCard = customer.LoyaltyCard != null ? new LoyaltyCardDto
                {
                    CardNumber = customer.LoyaltyCard.CardNumber,
                    Balance = customer.LoyaltyCard.Balance
                } : null,
                ArtPieces = customer.ArtPieces?.Select(ap => new ArtPieceReadDto
                {
                    Id = ap.Id,
                    Title = ap.Title,
                    Description = ap.Description,
                    Price = ap.Price
                }).ToList()
            };

            return Ok(customerDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomer([FromBody] CustomerCreateDto customerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var customer = new Customer
            {
                Name = customerDto.Name,
                Email = customerDto.Email,
                Phone = customerDto.Phone
            };

            await _customerRepository.AddAsync(customer);
            await _customerRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCustomerById), new { id = customer.Id }, customer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(int id, [FromBody] CustomerUpdateDto customerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            customer.Name = customerDto.Name;
            customer.Email = customerDto.Email;
            customer.Phone = customerDto.Phone;

            await _customerRepository.UpdateAsync(customer);
            await _customerRepository.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            await _customerRepository.DeleteAsync(customer);
            await _customerRepository.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("category-breakdown")]
        public async Task<IActionResult> GetCategoryBreakdown()
        {
            var customers = await _customerRepository.GetAllCustomersWithDetailsAsync();

            var categoryBreakdown = customers.Select(c => new
            {
                CustomerName = c.Name,
                LoyaltyCard = c.LoyaltyCard != null ? new { c.LoyaltyCard.CardNumber, c.LoyaltyCard.Balance } : null,
                TotalAmountSpent = c.ArtPieces?.Sum(ap => ap.Price) ?? 0
            }).OrderByDescending(c => c.TotalAmountSpent).ToList();

            return Ok(categoryBreakdown);
        }
    }
}
