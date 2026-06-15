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

        public async Task<Listing> UpdateAsync(Listing listing)
        {
            //Recherche de l'annonce
            Listing? existingListing = null;
            if (listing == null)
                throw new InvalidOperationException("Impossible de modifier l'annonce : listing est null!");
            else if (listing.VehicleFileID == 0)
                  throw new InvalidOperationException("Impossible de modifier l'annonce dont l'identifiant n'est pas renseigné!");
            else
                existingListing = await _unitOfWork.ListingRepository.GetByIDAsync(listing.VehicleFileID);
            
            if(existingListing == null)
                throw new InvalidOperationException("Impossible de modifier l'annonce car elle n'a pas été trouvée en base!");

            //Modification de l'annonce
            existingListing.Description = listing.Description;
            existingListing.PhotoUrl = listing.PhotoUrl;
            existingListing.IsAvailable = listing.IsAvailable;

            _unitOfWork.ListingRepository.Update(existingListing);
            await _unitOfWork.SaveChangesAsync();

            return existingListing;
        }

        public async Task<bool> DeleteAsync(Listing listing)
        {
            //Recherche de l'annonce
            Listing? existingListing = null;
            if (listing == null)
                throw new InvalidOperationException("Impossible de supprimer l'annonce : listing est null!");
            else if (listing.VehicleFileID == 0)
                throw new InvalidOperationException("Impossible de supprimer l'annonce dont l'identifiant n'est pas renseigné!");
            else
                existingListing = await _unitOfWork.ListingRepository.GetByIDAsync(listing.VehicleFileID);

            if (existingListing == null)
                return false;

            //Suppression de l'annonce
            _unitOfWork.ListingRepository.Remove(existingListing);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
