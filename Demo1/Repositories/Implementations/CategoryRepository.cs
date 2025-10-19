
using Microsoft.EntityFrameworkCore;
using Demo1.Data;
using Demo1.Models;
using Demo1.Repositories.Implementations;

namespace Demo1.Repositories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ArtDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Category>> GetAllCategoryWithDetailsAsync()
        {
            return await _dbSet
                .Include(c => c.ArtPieces)
                .ToListAsync();
        }
    }
}
