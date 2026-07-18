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
            if (model == null)
                throw new InvalidOperationException("Impossible de créer un modèle null!");

            if(model.BrandID == 0 && string.IsNullOrEmpty(model.Brand?.BrandName))
               throw new InvalidOperationException("Impossible de créer le modèle : la marque n'a pas été fournie!");

            //Gestion de la marque
            var brand = await _unitOfWork.BrandRepository.GetByIDAsync(model.BrandID) ?? await _unitOfWork.BrandRepository.GetByNameAsync(model.Brand.BrandName);
            //-> Création
            if (brand == null)
            {
                await _unitOfWork.BrandRepository.AddAsync(model.Brand);

            }
            //-> Récupération de celle-ci en base
            else
            {
                model.BrandID = brand.BrandID;
                model.Brand = brand;

                //On vérifie que le modèle n'existe pas déjà en base pour la marque
                if (await _unitOfWork.ModelRepository.ExistsByNameForBrandAsync(model.ModelName, brand.BrandID))
                    throw new InvalidOperationException($"Le modèle {model.ModelName} existe déjà pour {model.Brand.BrandName}!");
            }

            //Insertion du modèle en base
            await _unitOfWork.ModelRepository.AddAsync(model);
            await _unitOfWork.SaveChangesAsync();

            return model;

        }

        public async Task<Model> UpdateAsync(Model model)
        {
            if (model == null)
                throw new InvalidOperationException("Impossible de modifier un modèle null!");

            //Vérification que le modèle existe bien en base
            var existingModel = await _unitOfWork.ModelRepository.GetByIDAsync(model.ModelID);
            if (existingModel == null)
                throw new InvalidOperationException("Ce modèle n'existe pas en base donc il n'est pas modifiable!");

            //Si le nom du modèle ou la marque est à modifier            
            if (model.ModelName.ToUpper() != existingModel.ModelName.ToUpper() || model.BrandID != existingModel.BrandID)
            {
                if (await _unitOfWork.ModelRepository.ExistsByNameForBrandAsync(model.ModelName, model.BrandID))
                    throw new InvalidOperationException($"Le nom du modèle {model.ModelName} existe déjà pour la marque {model.Brand?.BrandName}");
            }
            existingModel.ModelName = model.ModelName;
            existingModel.BrandID = model.BrandID;            
            _unitOfWork.ModelRepository.Update(existingModel);
            await _unitOfWork.SaveChangesAsync();

            return model;
        }

        public async Task<bool> DeleteAsync(Model model)
        {
            if (model == null)
                throw new InvalidOperationException("Impossible de supprimer un modèle null!");

            var existingModel = await _unitOfWork.ModelRepository.GetByIDAsync(model.ModelID);
            if (existingModel == null)
                return false;

            var modelsForBrand = await _unitOfWork.ModelRepository.GetByBrandIDAsync(model.BrandID);
            if (!modelsForBrand.Any(m => m.ModelID != model.ModelID))
            {
                var brandToDelete = await _unitOfWork.BrandRepository.GetByIDAsync(model.BrandID);
                if (brandToDelete != null)
                    _unitOfWork.BrandRepository.Remove(brandToDelete);
                else
                    throw new InvalidOperationException("Ici brand ne devrait pas être null!");
            }                

            _unitOfWork.ModelRepository.Remove(model);
            await _unitOfWork.SaveChangesAsync();


            return true;
        }             

        public async Task<IEnumerable<Model>> GetByBrandIDAsync(int brandID)
        {
            return (await _unitOfWork.ModelRepository.GetByBrandIDAsync(brandID)).OrderBy(m => m.ModelName);

        }

        public async Task<Model?> GetByModelIDAsync(int modelID)
        {
            return await _unitOfWork.ModelRepository.GetByIDAsync(modelID);
        }

    }
}
