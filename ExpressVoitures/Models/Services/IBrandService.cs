using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Services
{
    public interface IBrandService
    {
        /// <summary>
        /// Crée en base une marque, de manière asynchrone
        /// </summary>
        /// <param name="brand">Marque à créer</param>
        /// <returns>Task représentant l'opération asynchrone dont le résulat contient la marque créée</returns>
        Task<Brand> CreateAsync(Brand brand);

        /// <summary>
        /// Modifie en base une marque, de manière asynchrone
        /// </summary>
        /// <param name="brand">Marque à modifier</param>
        /// <returns>Task représentant l'opération asynchrone dont le résulat contient la marque modifiée</returns>
        Task<Brand> UpdateAsync(Brand brand);

        /// <summary>
        /// Supprime en base une marque, de manière asynchrone
        /// </summary>
        /// <param name="brand">Marque à supprimer</param>
        /// <returns>Task représentant l'opération asynchrone dont le résultat contient true si la suppression a réussi
        /// et false dans le cas contraire</returns>
        Task<bool> DeleteAsync(Brand brand);

        /// <summary>
        /// Récupère de manière asynchrone toutes les marques triées par nom
        /// </summary>        
        /// <returns>Task représentant l'opération asynchrone dont le résultat contient la collection des marque triées par odre alphabétique</returns>
        Task<IEnumerable<Brand>> GetAllAsync();

        /// <summary>
        /// Récupère de manière asynchrone la marque à partir de son identifiant
        /// </summary>
        /// <param name="brandID">identifiant unique de la marque</param>
        /// <returns>La marque correspondante ou null si aucune marque ne correspond à l'identifiant</returns>
        Task<Brand?> GetByBrandIDAsync(int brandID);
    }
}
