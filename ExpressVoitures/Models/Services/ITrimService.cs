using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Services
{
    public interface ITrimService
    {
        /// <summary>
        /// Crée en base une finition, de manière asynchrone
        /// </summary>
        /// <param name="trim">Finition à créer</param>
        /// <returns>Task représentant l'opération asynchrone dont le résulat contient la finition créée</returns>
        Task<Trim> CreateAsync(Trim trim);

        /// <summary>
        /// Modifie une finition, de manière asynchrnone
        /// </summary>
        /// <param name="trim">Finition à modifier</param>
        /// <returns>Task représentant l'opération asynchrone dont le résulat contient la finition modifiée</returns>
        Task<Trim> UpdateAsync(Trim trim);

        /// <summary>
        /// Supprime en base une finition, de manière asynchrone
        /// </summary>
        /// <param name="trim">Finition à supprimer</param>
        /// <returns>Task représentant l'opération asynchrone dont le résultat contient true si la suppression a réussi
        /// et false dans le cas contraire</returns>
        Task<bool> DeleteAsync(Trim trim);
       

        /// <summary>
        /// Récupère de manière asynchrone les finitions d'un modèle
        /// </summary>
        /// <param name="modelID">identifiant du model dont les finitions sont à récupérer</param>
        /// <returns>Task représentant l'opération asynchrone dont le résultat contient la collection des finitions triées par odre alphabétique</returns>
        Task<IEnumerable<Trim>> GetByModelIDAsync(int modelID);

        /// <summary>
        /// Récupère de manière asynchrone la finition à partir de son identifiant
        /// </summary>
        /// <param name="trimID">identifiant unique de la finition</param>
        /// <returns>La finition correspondante ou null si aucune finition ne correspond à l'identifiant</returns>
        Task<Trim?> GetByTrimIDAsync(int trimID);

    }
}
