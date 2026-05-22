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

    }
}
