using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Repositories;

namespace ExpressVoitures.Models.Services
{
    public class ListingService : IListingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Listing> CreateAsync(Listing listing)
        {
            if (listing == null)
                throw new InvalidOperationException("Impossible de créer l'annonce : listing est null!");

            //Recherche du dossier de véhicule associé à l'annonce
            VehicleFile? existingVehicleFile = null;
            if (listing.VehicleFileID != 0)
                existingVehicleFile = await _unitOfWork.VehicleFileRepository.GetByIDAsync(listing.VehicleFileID);

            if (existingVehicleFile == null)
                throw new InvalidOperationException("Impossible de créer l'annonce car le dossier de véhicule associé n'a pas été trouvé!");

            listing.VehicleFile = existingVehicleFile;
            await _unitOfWork.ListingRepository.AddAsync(listing);
            await _unitOfWork.SaveChangesAsync();

            return listing;
        }
    }
}
