using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Repositories
{
    public interface IListingRepository : IGenericRepository<Listing>
    {
        /// <summary>
        /// Récupère de manière asynchrone les annonces disponibles dont le véhicule
        /// n'est pas encore vendu et dont la date de disponibilité est soit non renseignée
        /// soit arrivée à échéance
        /// </summary>
        /// <returns>Task qui représente l'opération asynchrone dont le résultat contient la
        /// collection des annonces disponibles et prêtes pour la vente</returns>
        Task<IEnumerable<Listing>> GetAvailableReadyForSaleAsync();

        /// <summary>
        /// Rend l'annonce indisponible
        /// </summary>
        /// <param name="fileVehicleID">identifiant du dossier de véhicule lié à l'annonce</param>
        /// <returns></returns>
        Task MarkUnavailableAsync(int fileVehicleID);
    }
}
