
using Demo1.Models;


namespace Demo1.Repositories
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        
        Task<IEnumerable<Category>> GetAllCategoryWithDetailsAsync();
        
    }
}
