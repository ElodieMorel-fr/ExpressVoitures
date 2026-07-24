using ExpressVoitures.Data;
using ExpressVoitures.Models.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace ExpressVoitures.Models.Repositories
{
    public class TrimRepository : GenericRepository<Trim>, ITrimRepository
    {
        public TrimRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            
        }     

        public async Task<IEnumerable<Trim>> GetByModelIDAsync(int ModelID)
        {
            return await _dbContext.Trims.Where(t => t.ModelID == ModelID).ToListAsync();
        }

        public async Task<bool> ExistsByNameForModelAsync(string trimName, int modelID)
        {            
            return await _dbContext.Trims.AnyAsync(t => t.TrimName.ToUpper() == trimName.ToUpper() && t.ModelID == modelID);
        }
    }
}
