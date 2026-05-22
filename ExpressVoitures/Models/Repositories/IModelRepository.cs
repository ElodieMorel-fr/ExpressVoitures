using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Repositories
{
    public interface IModelRepository : IGenericRepository<Model>
    {
        /// <summary>
        /// Récupère de manière asynchrone la liste des modèles pour une marque
        /// </summary>
        /// <param name="BrandID">identifiant de la marque dont les modèles sont à récupérer</param>
        /// <returns>Task qui représente l'opération asynchrone et dont le resultat contient la liste
        /// des modèles de la marque</returns>
        /// 
        Task<IEnumerable<Model>> GetByBrandIDAsync(int BrandID);

    }
}
