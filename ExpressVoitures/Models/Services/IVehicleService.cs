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
        Task<Vehicle> AddAsync(Vehicle vehicle);


        /// <summary>
        /// Modifie en base un véhicule, de manière asynchrone
        /// </summary>
        /// <param name="vehicle">Véhicule à modifier</param>
        /// <returns>Task représentant l'opération asynchrone dont le résulat contient le véhicule modifié</returns>
        Task<Vehicle> UpdateAsync(Vehicle vehicle);
    }
}
