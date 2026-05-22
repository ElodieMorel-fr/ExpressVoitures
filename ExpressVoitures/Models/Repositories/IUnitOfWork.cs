namespace ExpressVoitures.Models.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        public IBrandRepository BrandRepository { get; }

        public IModelRepository ModelRepository { get; }

        public ITrimRepository TrimRepository { get; }

        public IVehicleRepository VehicleRepository { get; }

        public IVehicleFileRepository VehicleFileRepository { get; }

        public IListingRepository ListingRepository { get; }

        Task<int> SaveChangesAsync();
    }
}
