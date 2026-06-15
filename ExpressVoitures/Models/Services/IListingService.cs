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

    }
}
