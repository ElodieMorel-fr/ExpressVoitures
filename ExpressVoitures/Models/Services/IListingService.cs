using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Services
{
    public interface IListingService
    {
        /// <summary>
        /// Crée en base une annonce, de manière asynchrone
        /// </summary>
        /// <param name="listing">Annonce à créer</param>
        /// <returns>Task représentant l'opération asynchrone dont le résulat contient l'annonce créée</returns>
        Task<Listing> CreateAsync(Listing listing);


        /// <summary>
        /// Modifie une annonce, de manière asynchrnone
        /// </summary>
        /// <param name="listing">Annonce à modifier</param>
        /// <returns>Task représentant l'opération asynchrone dont le résulat contient l'annonce modifiée</returns>
        Task<Listing> UpdateAsync(Listing listing);


        /// <summary>
        /// Supprime en base une annonce, de manière asynchrone
        /// </summary>
        /// <param name="listing">Annonce à supprimer</param>
        /// <returns>Task représentant l'opération asynchrone dont le résultat contient true si la suppression a réussi
        /// et false dans le cas contraire</returns>
        Task<bool> DeleteAsync(Listing listing);

        /// <summary>
        /// Upload le fichier image sur le serveur et renvoie l'URL publique permettant d'y accéder
        /// </summary>
        /// <param name="fileToUpload">fichier image à uploader</param>
        /// <returns>Task représentant l'opération asynchrone dont le résultat contient l'URL publique permettant d'accéder à l'image</returns>
        Task<string> UploadPhotoAsync(IFormFile fileToUpload);

        /// <summary>
        /// Supprime physiquement le fichier image associé à un dossier de véhicule
        /// </summary>
        /// <param name="fileVehicleID">identifiant du dossier de véhicule</param>
        /// <returns>
        /// Task représentant l'opération asynchrone dont le résultat contient :
        /// - true si la suppression a réussi,
        /// - false si la suppression a échoué,
        /// - null si aucune suppression n'était nécessaire.
        /// En cas d'échec, errorMessage contient le détail.
        /// </returns>
        Task<(bool? isDelete, string? errorMessage)> DeletePhotoByKeyAsync(int fileVehicleID);

        /// <summary>
        /// Récupère de manière asynchrone toutes les annonces disponibles triées par date de la 
        /// plus récente à la plus ancienne
        /// </summary>        
        /// <returns>Task représentant l'opération asynchrone dont le résultat contient la collection 
        /// des annonces disponibles triées par date</returns>
        Task<IEnumerable<Listing>> GetAvailableAsync();

        /// <summary>
        /// Marque l'annonce comme indisponible
        /// </summary>
        /// <param name="fileVehicleID">identifiant du dossier de véhicule lié à l'annonce</param>
        /// <returns></returns>
        Task MarkUnavailableAsync(int fileVehicleID);

    }
}
