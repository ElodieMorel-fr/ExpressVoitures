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

        public async Task<IEnumerable<Model>> GetByBrandIDAsync(int brandID)
        {
            return await _dbContext.Models.Where(m => m.BrandID == brandID).ToListAsync();
        }
               

        public async Task<bool> ExistsByNameForBrandAsync(string modelName, int brandID)
        {
            return await _dbContext.Models.AnyAsync(m => m.ModelName.ToUpper() == modelName.ToUpper() && m.BrandID == brandID);
        }

        public async Task<List<Model>?> GetByNameAsync(string modelName)
        {
            return await _dbContext.Models.Where(m => m.ModelName.ToUpper() == modelName.ToUpper()).ToListAsync();
        }
    }
}
