using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Repositories
{
    public interface IListingRepository : IGenericRepository<Listing>
    {
        /// <summary>
        /// Récupère de manière asynchrone la liste des annonces selon la disponibilité spécifiée
        /// </summary>
        /// <param name="isAvailable">true pour récupérer les annonces disponibles, false pour récupérer les annonces non disponibles</param>
        /// <returns>Task qui représente l'opération asynchrone dont le résultat contient la liste des annonces selon la disponibilité spécifiée</returns>
        Task<IEnumerable<Listing>> GetByAvailabilityAsync(bool isAvailable);
    }
}
