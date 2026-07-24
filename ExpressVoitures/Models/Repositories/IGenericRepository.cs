namespace ExpressVoitures.Models.Repositories
{
    public interface IGenericRepository<T> where T:class
    {
       /// <summary>
       /// Ajoute de manière asynchrone l'entité de type T au contexte de base de données
       /// </summary>
       /// <param name="entity">Entité à ajouter</param>
       /// <returns>Task qui représente l'opération asynchrone</returns>
        Task AddAsync(T entity);

        /// <summary>
        /// Récupère de manière asynchone toutes les entités de type T du contexte de base de données
        /// </summary>
        /// <returns>Task qui représente l'opération asynchrone dont le résultat contient la liste de
        /// toutes les entités de type T</returns>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Récupère de manière asynchrone l'entité de type T dont la clé primaire correspond à l'identifiant spécifié
        /// </summary>
        /// <param name="ID">Identifiant de l'entité à récupérer</param>
        /// <returns>Task qui représente l'opération asynchrone dont le résultat contient l'entité de type T ou Null
        /// </returns>
        Task<T?> GetByIDAsync(int ID);

        /// <summary>
        /// Modifie dans le contexte de base de données l'entité donné de type T
        /// </summary>    
        /// <param name="entity">Entité à modifier</param>
        void Update(T entity);

        /// <summary>
        /// Retire du contexte de base de données l'entité donné de type T
        /// </summary>
        /// <param name="entity">Entité de type T à retirer</param>
        void Remove(T entity);

    }
}
