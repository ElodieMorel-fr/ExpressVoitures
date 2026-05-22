using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Repositories
{
    public interface IBrandRepository : IGenericRepository<Brand>
    {
        public Task<bool> ExistsByNameAsync(string name);
    }
}
