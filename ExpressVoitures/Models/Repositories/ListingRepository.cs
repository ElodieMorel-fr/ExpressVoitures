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
            return await _dbContext.Listings.Include(l => l.VehicleFile)
                                            .ThenInclude(vf => vf.Vehicle)
                                            .ThenInclude(v => v.Trim)
                                            .ThenInclude(t => t.Model)
                                            .ThenInclude(m => m.Brand)
                                            .Where(l => l.IsAvailable == isAvailable).ToListAsync();
        }

        public async Task MarkUnavailableAsync(int fileVehicleID)
        {
            Listing? listing = await _dbContext.Listings.SingleOrDefaultAsync(l => l.VehicleFileID == fileVehicleID);
            if(listing is null)
                throw new InvalidOperationException($"l'annonce {fileVehicleID} n'a pas été trouvée!");
            listing.IsAvailable = false;            
            await _dbContext.SaveChangesAsync();
        }

    }
}
