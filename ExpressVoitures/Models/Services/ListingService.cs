using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Repositories;

namespace ExpressVoitures.Models.Services
{
    public class ListingService : IListingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webEnvironment;
        private const string DIRECTORY_NAME = "images";

        public ListingService(IUnitOfWork unitOfWork, IWebHostEnvironment environment)
        {
            _unitOfWork = unitOfWork;
            _webEnvironment = environment;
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
            if(listing.PhotoUrl is not null)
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


        public async Task<string> UploadPhotoAsync(IFormFile fileToUpload)
        {
            //Création du dossier si besoin            
            string pathDirectory = Path.Combine(_webEnvironment.WebRootPath, DIRECTORY_NAME);
            if (!Directory.Exists(pathDirectory))
            {
                Directory.CreateDirectory(pathDirectory);
            }

            //Copie du fichier sur le serveur
            string fileName = $"{Guid.NewGuid()}{Path.GetExtension(fileToUpload.FileName)}";
            using (FileStream photoStream = new FileStream(Path.Combine(pathDirectory, fileName), FileMode.Create))
            {
                await fileToUpload.CopyToAsync(photoStream);

            }

            return $"/{DIRECTORY_NAME}/{fileName}";
        }

        public async Task<(bool? isDelete, string? errorMessage)> DeletePhotoByKeyAsync(int fileVehicleID)
        {
            string? errorMessageResult = null;
            bool? isDeleteResult = null;
            Listing? listing = await _unitOfWork.ListingRepository.GetByIDAsync(fileVehicleID);
            if (listing != null)
            {
                if(listing.PhotoUrl is not null)
                {
                    string pathPhoto = Path.Combine(_webEnvironment.WebRootPath, listing.PhotoUrl.TrimStart('/'));                    
                    if (File.Exists(pathPhoto))
                    {
                        File.Delete(pathPhoto);
                        isDeleteResult = true;
                    }
                    else
                    {
                        errorMessageResult = $"le fichier {pathPhoto} n'a pas été trouvé!";
                        isDeleteResult = false;
                    }
                }
                
            }
            return (isDeleteResult, errorMessageResult);

        }

        public async Task<IEnumerable<Listing>> GetAvailableReadyForSaleAsync()
        {
            return await _unitOfWork.ListingRepository.GetAvailableReadyForSaleAsync();

        }

        public async Task MarkUnavailableAsync(int fileVehicleID)
        {
            await _unitOfWork.ListingRepository.MarkUnavailableAsync(fileVehicleID);
        }

        public async Task<Listing?> GetByVehicleIDAsync(int fileVehicleID)
        {
            return await _unitOfWork.ListingRepository.GetByIDAsync(fileVehicleID);
        }
    }
}
