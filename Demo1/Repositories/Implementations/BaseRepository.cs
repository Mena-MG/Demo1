using Microsoft.EntityFrameworkCore;
using Demo1.Data;
using System.Linq.Expressions;

namespace Demo1.Repositories.Implementations
{


    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly ArtDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public BaseRepository(ArtDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
            //SaveChangesAsync();
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();


        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
            //return await _dbSet.FirstOrDefaultAsync(ss=>ss.);
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);

            return entity;
        }

        public virtual Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            return Task.CompletedTask;
        }

        public virtual Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            return Task.CompletedTask;
        }


    }
}
