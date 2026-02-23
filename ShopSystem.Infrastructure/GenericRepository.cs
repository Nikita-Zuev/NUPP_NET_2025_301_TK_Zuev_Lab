using Microsoft.EntityFrameworkCore; 
using ShopSystem.Infrastructure.Models;

namespace ShopSystem.Infrastructure 
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        private readonly ShopSystemContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(ShopSystemContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<T> GetByIdAsync(Guid id) => await _dbSet.FindAsync(id);

        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);


        public Task Update(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            return Task.CompletedTask;
        }

        public Task Delete(T entity)
        {
            _dbSet.Remove(entity);
            return Task.CompletedTask;
        }
    }
}