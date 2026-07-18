using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Services
{
    public interface IModelService
    {
        /// <summary>
        /// Crée en base un modèle, de manière asynchrone
        /// </summary>
        /// <param name="model">Modèle à créer</param>
        /// <returns>Task représentant l'opération asynchrone dont le résulat contient le modèle créé</returns>
        Task<Model> CreateAsync(Model model);

        /// <summary>
        /// Modifie un modèle, de manière asynchrnone
        /// </summary>
        /// <param name="model">Modèle à modifier</param>
        /// <returns>Task représentant l'opération asynchrone dont le résulat contient le modèle modifiée</returns>
        Task<Model> UpdateAsync(Model model);


        /// <summary>
        /// Supprime en base un modèle, de manière asynchrone
        /// </summary>
        /// <param name="model">Modèle à supprimer</param>
        /// <returns>Task représentant l'opération asynchrone dont le résultat contient true si la suppression a réussi
        /// et false dans le cas contraire</returns>
        Task<bool> DeleteAsync(Model model);


        /// <summary>
        /// Récupère de manière asynchrone les modèles d'une marque
        /// </summary>
        /// <param name="brandID">identifiant de la marque dont les modèles sont à récupérer</param>
        /// <returns>Task représentant l'opération asynchrone dont le résultat contient la collection des modèles triés par odre alphabétique</returns>
        Task<IEnumerable<Model>> GetByBrandIDAsync(int brandID);

        /// <summary>
        /// Récupère de manière asynchrone le modèle à partir de son identifiant
        /// </summary>
        /// <param name="modelID">identifiant unique du modèle</param>
        /// <returns>Le model correspondant ou null si aucun modèle ne correspond à l'identifiant</returns>
        Task<Model?> GetByModelIDAsync(int modelID);

    }
}
