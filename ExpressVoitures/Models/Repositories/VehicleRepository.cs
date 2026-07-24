using ExpressVoitures.Data;
using ExpressVoitures.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpressVoitures.Models.Repositories
{
    public class VehicleRepository : GenericRepository<Vehicle>, IVehicleRepository
    {
        public VehicleRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            
        }

        public async Task<Vehicle?> GetByVINCodeAsync(string VINCode)
        {            
            return await _dbContext.Vehicles.Include(v => v.Trim).ThenInclude(t => t.Model).ThenInclude(m => m.Brand)
                                            .Include(v => v.VehicleFile).ThenInclude(v => v.Listing)
                                            .SingleOrDefaultAsync(v => v.VINCode.ToUpper() == VINCode.ToUpper());
        }

        public override async Task<IEnumerable<Vehicle>> GetAllAsync()
        {
            return await _dbContext.Vehicles.Include(v => v.Trim).ThenInclude(t => t.Model).ThenInclude(m => m.Brand)
                                            .Include(v => v.VehicleFile).ThenInclude(v => v.Listing)
                                            .ToListAsync();
            
        }

        public async Task<bool> ExistsByTrimIdAsync(int trimID)
        {
            return await _dbContext.Vehicles.AnyAsync(v => v.TrimID == trimID);
        }
    }
}
