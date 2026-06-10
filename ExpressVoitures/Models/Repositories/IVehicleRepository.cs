using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Repositories
{
    public interface IVehicleRepository : IGenericRepository<Vehicle>
    {
        /// <summary>
        /// Récupère de manière asynchrone, un véhicule d'après son code VIN
        /// </summary>
        /// <param name="VINCode">code VIN du véhicule à récupérer</param>
        /// <returns>Task qui représente l'opération asynchrone dont le résultat contient le véhicule correspondant s'il existe, sinon null</returns>
        Task<Vehicle?> GetByVINCodeAsync(string VINCode);
    }
}
