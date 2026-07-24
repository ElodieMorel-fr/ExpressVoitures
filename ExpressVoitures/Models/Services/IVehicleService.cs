using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Services
{
    public interface IVehicleService
    {
        /// <summary>
        /// Crée en base un véhicule, de manière asynchrone
        /// </summary>
        /// <param name="vehicle">Véhicule à créer</param>
        /// <returns>Task représentant l'opération asynchrone dont le résulat contient le véhicule créé</returns>
        Task<Vehicle> CreateAsync(Vehicle vehicle);


        /// <summary>
        /// Modifie en base un véhicule, de manière asynchrone
        /// </summary>
        /// <param name="vehicle">Véhicule à modifier</param>
        /// <returns>Task représentant l'opération asynchrone dont le résulat contient le véhicule modifié</returns>
        Task<Vehicle> UpdateAsync(Vehicle vehicle);

        /// <summary>
        /// Supprime en base un vehicule, de manière asynchrone
        /// </summary>
        /// <param name="vehicle">Véhicule à supprimer</param>
        /// <returns>Task représentant l'opération asynchrone dont le résultat contient true si la suppression a réussi
        /// et false dans le cas contraire</returns>
        Task<bool> DeleteAsync(Vehicle vehicle);

        /// <summary>
        /// Récupère de manière asynchrone tous les véhicules triés par date d'achat du plus récent au plus ancien
        /// </summary>
        /// <returns>liste des véhicules de l'inventaire</returns>
        Task<List<Vehicle>> GetAllVehiclesInInventoryAsync();

        /// <summary>
        /// Récupère de manière asynchrone le véhicule du code VIN spécifié
        /// </summary>
        /// <param name="vin">Code VIN du véhicule à récupérer</param>
        /// <returns>Task qui représente l'opération asynchrone dont le résultat contient le véhicule ou Null
        /// </returns>      
        Task<Vehicle?> GetByVINCodeAsync(string vin);
    }
}
