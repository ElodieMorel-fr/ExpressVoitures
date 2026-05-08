using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Repositories
{
    public interface ITrimRepository : IGenericRepository<Trim>
    {

        /// <summary>
        /// Récupère de manière asynchrone la liste des finitions pour un modèle
        /// </summary>
        /// <param name="ModelID">identifiant du modèle dont les finitions sont à récupérer</param>
        /// <returns>Task qui représente l'opération asynchrone et dont le résultat contient la liste
        /// des finitions du modèle</returns>
        Task<IEnumerable<Trim>> GetByModelIDAsync(int ModelID);
    }
}
