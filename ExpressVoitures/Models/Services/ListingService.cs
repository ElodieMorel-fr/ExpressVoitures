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

        public async Task<Listing> CreateAsync(Listing listing, IFormFile? photoFile = null)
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
            //Upload de la photo si besoin            
            if (photoFile is not null)
            {
                listing.PhotoUrl = await UploadPhotoAsync(photoFile);
              
            }

            await _unitOfWork.ListingRepository.AddAsync(listing);
            await _unitOfWork.SaveChangesAsync();

            return listing;
        }

        public async Task<Listing> UpdateAsync(Listing listing, IFormFile? photoFile=null)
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

            //Upload de la photo si besoin            
            if (photoFile is not null)
            {
                listing.PhotoUrl = await UploadPhotoAsync(photoFile);

                //Suppression de l'ancienne photo
                if (existingListing.PhotoUrl is not null)
                    DeletePhoto(existingListing.PhotoUrl);                         
            }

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
            if (listing == null)
                throw new InvalidOperationException("Impossible de supprimer l'annonce : listing est null!");
            else if (listing.VehicleFileID == 0)
                throw new InvalidOperationException("Impossible de supprimer l'annonce dont l'identifiant n'est pas renseigné!");

            //Recherche de l'annonce
            Listing? existingListing  = await _unitOfWork.ListingRepository.GetByIDAsync(listing.VehicleFileID);
            if (existingListing == null)
            {
                return false;
            }           
            string photoURL = existingListing.PhotoUrl??string.Empty;

            //Suppression de l'annonce
            _unitOfWork.ListingRepository.Remove(existingListing);
            int resultEF = await _unitOfWork.SaveChangesAsync();

            //Suppression du fichier photo
            if(resultEF > 0)
                DeletePhoto(photoURL);

            return true;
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


        //Upload le fichier image sur le serveur et renvoie l'URL publique permettant d'y accéder
        private async Task<string> UploadPhotoAsync(IFormFile fileToUpload)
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

        //Supprime le fichier image sur le serveur et renvoie le resultat de cette suppression : 
        //-> true : le fichier a été supprimé
        //-> false : le fichier n'a pas pu être supprimé
        //-> null : le fichier n'a pas eu besoin d'être supprimé (photoURL vide)
        private bool? DeletePhoto(string photoURL)
        {
            if (!string.IsNullOrEmpty(photoURL))
            {
                string pathPhoto = Path.Combine(_webEnvironment.WebRootPath, photoURL.TrimStart('/'));
                if (File.Exists(pathPhoto))
                {
                    File.Delete(pathPhoto);
                    return true;
                }
                return false;
            }
            return null;
        }
        
    }
}
