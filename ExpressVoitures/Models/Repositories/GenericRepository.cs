using ExpressVoitures.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpressVoitures.Models.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _dbContext;

        public GenericRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);            
            
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbContext.Set<T>().ToListAsync();
        }

        public virtual async Task<T?> GetByIDAsync(int ID)
        {
            return await _dbContext.Set<T>().FindAsync(ID);
        }

        public void Remove(T entity)
        {
            _dbContext.Set<T>().Remove(entity);
            
        }

        public void Update(T entity)
        {
            _dbContext.Set<T>().Update(entity);            
        }
    }
}
