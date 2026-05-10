using Ecommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;



namespace Ecommerce.Infrastructure.Repositories
{
    public class BaseRepository<TContext,TEntity>(TContext context) : IBaseRepository<TEntity>
        where TEntity : class, new()
        where TContext : DbContext
    {
        protected readonly TContext _context = context;

        public async Task AddAsync(TEntity entity)
        {
               await _context.AddAsync(entity);
                await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(TEntity entity)
        {
                 _context.Remove(entity);
                await _context.SaveChangesAsync();
        }

        public async Task<List<TEntity>> GetAllAsync()
        {
               var data= await _context.Set<TEntity>().ToListAsync();
                return data;
        }

        public async Task<TEntity> GetByIdAsync(int id)
        {
                TEntity? data = await _context.Set<TEntity>().FindAsync(id);
                return data!;
        }

        public async Task UpdateAsync(TEntity entity)
        {
                _context.Set<TEntity>().Update(entity);
                await _context.SaveChangesAsync();
        }
    }
}
