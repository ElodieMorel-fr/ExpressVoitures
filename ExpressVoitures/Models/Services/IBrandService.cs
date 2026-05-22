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
    }
}
