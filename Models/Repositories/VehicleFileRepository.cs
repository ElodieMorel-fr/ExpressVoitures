using ExpressVoitures.Data;
using ExpressVoitures.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpressVoitures.Models.Repositories
{
    public class VehicleFileRepository : GenericRepository<VehicleFile>, IVehicleFileRepository
    {
        public VehicleFileRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            
        }
        
        public async Task<IEnumerable<VehicleFile>> GetSoldVehicles()
        {
            return await _dbContext.VehicleFiles.Where(vf => vf.SaleDate != null).ToListAsync();

        }
        
        public async Task<IEnumerable<VehicleFile>> GetVehiclesForSale()
        {
            return await _dbContext.VehicleFiles.Where(vf => vf.RepairCost != null && vf.SaleDate == null).ToListAsync();
        }
       
        public async Task<IEnumerable<VehicleFile>> GetVehiclesToRepair()
        {
            return await _dbContext.VehicleFiles.Where(vf => vf.RepairCost == null).ToListAsync();
        }
    }
}
