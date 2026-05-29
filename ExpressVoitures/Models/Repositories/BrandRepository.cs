using ExpressVoitures.Data;
using ExpressVoitures.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpressVoitures.Models.Repositories
{
    public class BrandRepository : GenericRepository<Brand>, IBrandRepository
    {
        public BrandRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _dbContext.Brands.AnyAsync(b => b.BrandName.ToUpper() == name.ToUpper());
        }

        public async Task<Brand?> GetByNameAsync(string name)
        {
            return await _dbContext.Brands.SingleOrDefaultAsync(b => b.BrandName.ToUpper() == name.ToUpper());
        }
    }
}
