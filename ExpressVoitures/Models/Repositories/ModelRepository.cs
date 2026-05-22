using ExpressVoitures.Data;
using ExpressVoitures.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpressVoitures.Models.Repositories
{
    public class ModelRepository : GenericRepository<Model>, IModelRepository
    {
        public ModelRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
                
           
        }

        public async Task<IEnumerable<Model>> GetByBrandIDAsync(int BrandID)
        {
            return await _dbContext.Models.Where(m => m.BrandID == BrandID).ToListAsync();
        }
    }
}
