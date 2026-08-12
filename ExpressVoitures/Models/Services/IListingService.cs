using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Services
{
    public interface IListingService
    {
        /// <summary>
        /// Crée en base une annonce, de manière asynchrone
        /// </summary>
        /// <param name="listing">Annonce à créer</param>
        /// <param name="photoFile">Fichier photo fourni pour l'image</param>
        /// <returns>Task représentant l'opération asynchrone dont le résulat contient l'annonce créée</returns>
        Task<Listing> CreateAsync(Listing listing, IFormFile? photoFile = null);


        /// <summary>
        /// Modifie une annonce, de manière asynchrnone
        /// </summary>
        /// <param name="listing">Annonce à modifier</param>
        /// <param name="photoFile">Fichier photo fourni lors d'une modification de l'image</param>
        /// <returns>Task représentant l'opération asynchrone dont le résulat contient l'annonce modifiée</returns>
        Task<Listing> UpdateAsync(Listing listing, IFormFile? photoFile=null);


        /// <summary>
        /// Supprime en base une annonce, de manière asynchrone
        /// </summary>
        /// <param name="listing">Annonce à supprimer</param>
        /// <returns>Task représentant l'opération asynchrone dont le résultat contient true si la suppression a réussi
        /// et false dans le cas contraire</returns>
        Task<bool> DeleteAsync(Listing listing);       
                
        /// <summary>
        /// Récupère de manière asynchrone les annonces disponibles dont le véhicule
        /// n'est pas encore vendu et dont la date de disponibilité est soit non renseignée
        /// soit arrivée à échéance
        /// </summary>
        /// <returns>Task qui représente l'opération asynchrone dont le résultat contient la
        /// collection des annonces disponibles et prêtes pour la vente</returns>
        Task<IEnumerable<Listing>> GetAvailableReadyForSaleAsync();

        /// <summary>
        /// Marque l'annonce comme indisponible
        /// </summary>
        /// <param name="fileVehicleID">identifiant du dossier de véhicule lié à l'annonce</param>
        /// <returns></returns>
        Task MarkUnavailableAsync(int fileVehicleID);

        /// <summary>
        /// Récupère de manière asynchrone l'annonce associée au dossier de véhicule
        /// avec les informations complètes (dossier, véhicule, marque, modèle et finition)
        /// </summary>
        /// <returns>Task qui représente l'opération asynchrone dont le résultat contient l'annonce
        /// et toutes les informations rattachées</returns>
        Task<Listing?> GetByVehicleIDAsync(int fileVehicleID);

    }
}
