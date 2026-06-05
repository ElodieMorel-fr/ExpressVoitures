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

        /// <summary>
        /// Vérifie si un nom de finition existe déjà pour un modèle donnée
        /// La comparaison est effectuée en majuscules pour garantir une vérification insensible à la casse
        /// </summary>
        /// <param name="trimName">nom de la finition à vérifier</param>
        /// <param name="modelID">identifiant du modèle associé à la finition</param>
        /// <returns>Task qui représente l'opération asynchrone et dont le resultat indique :  
        /// - true si la finition existe déjà pour le modèle
        /// - false si la finition n'existe pas pour le modèle</returns>
        Task<bool> ExistsByNameForModelAsync(string trimName, int modelID);
    }
}
