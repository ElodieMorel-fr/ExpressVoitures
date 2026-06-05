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
        Task<IEnumerable<Model>> GetByBrandIDAsync(int brandID);

        /// <summary>
        /// Vérifie si un nom de modèle existe déjà pour une marque donnée
        /// La comparaison est effectuée en majuscules pour garantir une vérification insensible à la casse
        /// </summary>
        /// <param name="modelName">nom du modèle à vérifier</param>
        /// <param name="brandID">identifiant de la marque associée au modèle</param>
        /// <returns>Task qui représente l'opération asynchrone et dont le resultat indique :  
        /// - true si le modèle existe déjà pour cette marque
        /// - false si le modèle n'existe pas pour cette marque</returns>
        Task<bool> ExistsByNameForBrandAsync(string modelName, int brandID);

        /// <summary>
        /// Récupère de manière asynchrone la liste des modèles correspondant à un nom donné
        /// La comparaison est effectuée en majuscules pour garantir une vérification insensible à la casse
        /// </summary>
        /// <param name="modelName">nom du modèle à rechercher</param>
        /// <returns>Task qui représente l'opération asynchrone et dont le resultat contient la liste
        /// des modèles portant ce nom</returns>
        Task<List<Model>?> GetByNameAsync(string modelName);
    }
}
