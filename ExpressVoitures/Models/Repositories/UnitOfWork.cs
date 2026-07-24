using ExpressVoitures.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpressVoitures.Models.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;

        public UnitOfWork(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
            BrandRepository = new BrandRepository(_dbContext);
            ModelRepository = new ModelRepository(_dbContext);
            TrimRepository = new TrimRepository(_dbContext);
            VehicleRepository = new VehicleRepository(_dbContext);
            VehicleFileRepository = new VehicleFileRepository(_dbContext);
            ListingRepository = new ListingRepository(_dbContext);

        }

        public IBrandRepository BrandRepository { get; private set; }

        public IModelRepository ModelRepository { get; private set; }

        public ITrimRepository TrimRepository { get; private set; }

        public IVehicleRepository VehicleRepository { get; private set; }

        public IVehicleFileRepository VehicleFileRepository { get; private set; }

        public IListingRepository ListingRepository { get; private set; }

        public async Task<int> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}
