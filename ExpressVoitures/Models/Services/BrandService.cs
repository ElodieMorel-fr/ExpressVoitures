using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Repositories;

namespace ExpressVoitures.Models.Services
{
    public class BrandService : IBrandService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BrandService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Brand> CreateAsync(Brand brand)
        {
            if (await _unitOfWork.BrandRepository.ExistsByNameAsync(brand.BrandName))
                throw new InvalidOperationException("Cette marque existe déjà!");

            await _unitOfWork.BrandRepository.AddAsync(brand);
            await _unitOfWork.SaveChangesAsync();

            return brand;
        }       

        public async Task<Brand> UpdateAsync(Brand brand)
        {   
            var brandToUpdate = await _unitOfWork.BrandRepository.GetByIDAsync(brand.BrandID);
            if (brandToUpdate == null)
                throw new InvalidOperationException("Cette marque n'existe pas en base donc elle n'est pas modifiable!");

            brandToUpdate.BrandName = brand.BrandName;
            _unitOfWork.BrandRepository.Update(brandToUpdate);

            await _unitOfWork.SaveChangesAsync();

            return brandToUpdate;         
        }

        public async Task<bool> DeleteAsync(Brand brand)
        {
            var brandToDelete = await _unitOfWork.BrandRepository.GetByIDAsync(brand.BrandID);
            if (brandToDelete == null)
                return false;

            _unitOfWork.BrandRepository.Remove(brandToDelete);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<Brand>> GetAllAsync()
        {
            return (await _unitOfWork.BrandRepository.GetAllAsync()).OrderBy(b => b.BrandName);

        }
    }
}
