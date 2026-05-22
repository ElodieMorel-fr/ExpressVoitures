using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Repositories
{
    public interface IVehicleFileRepository : IGenericRepository<VehicleFile>
    {
        /// <summary>
        /// Récupère de manière asynchrone la liste des véhicules à réparer
        /// </summary>
        /// <returns>Task qui représente l'opération asynchrone dont le résultat contient la 
        /// liste des véhicules à réparer</returns>
        Task<IEnumerable<VehicleFile>> GetVehiclesToRepair();

        /// <summary>
        /// Récupère de manière asynchrone la liste des véhicules à vendre
        /// </summary>
        /// <returns>Task qui représente l'opération asynchrone dont le résultat contient la 
        /// liste des véhicules à vendre</returns>
        Task<IEnumerable<VehicleFile>> GetVehiclesForSale();

        /// <summary>
        /// Récupère de manière asynchrone la liste des véhicules vendus
        /// </summary>
        /// <returns>Task qui représente l'opération asynchrone dont le résultat contient la 
        /// liste des véhicules vendus</returns>
        Task<IEnumerable<VehicleFile>> GetSoldVehicles();


    }
}
