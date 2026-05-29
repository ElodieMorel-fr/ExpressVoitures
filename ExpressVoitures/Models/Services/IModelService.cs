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
    }
}
