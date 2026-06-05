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


    }
}
