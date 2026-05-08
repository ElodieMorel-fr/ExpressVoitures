using ExpressVoitures.Data;
using ExpressVoitures.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpressVoitures.Models.Repositories
{
    public class ListingRepository : GenericRepository<Listing>, IListingRepository
    {
        public ListingRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            
        }

        public async Task<IEnumerable<Listing>> GetByAvailabilityAsync(bool isAvailable)
        {
            return await _dbContext.Listings.Where(l => l.IsAvailable == isAvailable).ToListAsync();
        }
    }
}
