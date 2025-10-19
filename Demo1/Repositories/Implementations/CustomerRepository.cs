
using Microsoft.EntityFrameworkCore;
using Demo1.Data;
using Demo1.Models;
using Demo1.Repositories.Implementations;
using Demo1.Repositories;

namespace Demo1.Repositories
{
    public class CustomerRepository : BaseRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(ArtDbContext context) : base(context)
        {
        }

       

        public async Task<IEnumerable<Customer>> GetAllCustomersWithDetailsAsync()
        {
            return await _dbSet
                .Include(s => s.ArtPieces)!
                .ThenInclude(s=>s.Categories)
                .Include(s => s.LoyaltyCard)
                .ToListAsync();

        }

    }
}
