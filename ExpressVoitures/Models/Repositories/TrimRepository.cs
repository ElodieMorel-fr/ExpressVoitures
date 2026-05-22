using ExpressVoitures.Data;
using ExpressVoitures.Models.Entities;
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
    }
}
