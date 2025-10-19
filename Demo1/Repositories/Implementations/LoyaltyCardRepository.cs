
using Microsoft.EntityFrameworkCore;
using Demo1.Data;
using Demo1.Models;
using Demo1.Repositories.Implementations;
using Demo1.Repositories;

namespace Demo1.Repositories
{
    public class LoyaltyCardRepository : BaseRepository<LoyaltyCard>, ILoyaltyCardRepository
    {
        public LoyaltyCardRepository(ArtDbContext context) : base(context)
        {
        }


        public async Task<bool> IsCardNumberUniqueAsync(string name)
        {
            return !await _dbSet.AnyAsync(s => s.CardNumber == name);
        }
        public async Task<IEnumerable<LoyaltyCard>> GetAllLoyaltyCardWithDetailsAsync()
        {
             
            return await _dbSet.Include(c => c.Customer).ToListAsync();


        }
    }
}
