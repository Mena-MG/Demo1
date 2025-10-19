
using Microsoft.EntityFrameworkCore;
using Demo1.Data;
using Demo1.Models;
using Demo1.Repositories.Implementations;
using Demo1.Repositories;

namespace Demo1.Repositories
{
    public class ArtPieceRepository : BaseRepository<ArtPiece>, IArtPieceRepository
    {
        public ArtPieceRepository(ArtDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ArtPiece>> GetAllArtPiecesWithDetailsAsync()
        {
            return await _dbSet
                .Include(ap => ap.Customer)
                .Include(ap => ap.Categories)
                .ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetArtPiecesByCategoryAsync()
        {
            return await _context.Categories
                .Include(c => c.ArtPieces)
                .ToListAsync();
        }

        public async Task<IEnumerable<Customer>> GetDistinctCustomersAsync()
        {
            return await _dbSet
                .Where(ap => ap.Customer != null)
                .Select(ap => ap.Customer!)
                .Distinct()
                .ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetCategorySpendingSummaryAsync()
        {
            return await _context.Categories
                .Include(c => c.ArtPieces)!
                .ThenInclude(ap => ap.Customer)!
                .ThenInclude(c => c!.LoyaltyCard)
                .ToListAsync();
        }
    }
}
