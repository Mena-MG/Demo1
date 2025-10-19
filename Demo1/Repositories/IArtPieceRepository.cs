using Demo1.Models;

namespace Demo1.Repositories
{
    public interface IArtPieceRepository : IBaseRepository<ArtPiece>
    {
        Task<IEnumerable<ArtPiece>> GetAllArtPiecesWithDetailsAsync();
        Task<IEnumerable<Category>> GetArtPiecesByCategoryAsync();
        Task<IEnumerable<Customer>> GetDistinctCustomersAsync();
        Task<IEnumerable<Category>> GetCategorySpendingSummaryAsync();
    }
}
