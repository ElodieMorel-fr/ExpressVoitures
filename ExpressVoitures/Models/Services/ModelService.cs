using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Repositories;

namespace ExpressVoitures.Models.Services
{
    public class ModelService : IModelService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ModelService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

        }

        public async Task<Model> CreateAsync(Model model)
        {
            //Gestion de la marque
            var brand = await _unitOfWork.BrandRepository.GetByIDAsync(model.BrandID) ?? await _unitOfWork.BrandRepository.GetByNameAsync(model.Brand.BrandName);           
            //-> Création
            if(brand == null)
            {
                await _unitOfWork.BrandRepository.AddAsync(model.Brand);

            }
            //-> Récupération de celle-ci en base
            else
            {
                model.BrandID = brand.BrandID;
                model.Brand = brand;

                //On vérifie que le modèle n'existe pas déjà en base pour la marque
                if(await _unitOfWork.ModelRepository.ExistsByNameForBrandAsync(model.ModelName, brand.BrandID))                
                    throw new InvalidOperationException($"Le modèle {model.ModelName} existe déjà pour {model.Brand.BrandName}!");
            }

            //Insertion du modèle en base
            await _unitOfWork.ModelRepository.AddAsync(model);
            await _unitOfWork.SaveChangesAsync();
            
            return model;

        }
    }
}
