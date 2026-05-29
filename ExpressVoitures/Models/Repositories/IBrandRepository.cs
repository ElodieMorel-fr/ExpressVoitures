using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Repositories
{
    public interface IBrandRepository : IGenericRepository<Brand>
    {
        /// <summary>
        /// Vérifie si un nom de marque existe déjà
        /// La comparaison est effectuée en majuscules pour garantir une vérification insensible à la casse
        /// </summary>
        /// <param name="name">nom de la marque à vérifier</param>
        /// <returns>Task qui représente l'opération asynchrone et dont le resultat indique :  
        /// - true si la marque existe déjà en base
        /// - false si la marque n'existe pas en base</returns>
        Task<bool> ExistsByNameAsync(string name);

        /// <summary>
        /// Récupère une marque à partir de son nom
        /// La comparaison est effectuée en majuscules pour garantir une vérification insensible à la casse
        /// </summary>
        /// <param name="name">nom de la marque à récupérer</param>
        /// <returns>La marque correspondante si elle existe, sinon null</returns>
        Task<Brand?> GetByNameAsync(string name);
    }
}
