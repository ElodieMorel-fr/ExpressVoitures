using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Repositories;

namespace ExpressVoitures.Models.Services
{
    public class TrimService : ITrimService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrimService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Trim> CreateAsync(Trim trim)
        {
            if (trim == null)
                throw new InvalidOperationException("Impossible de créer une finition null");

            if (trim.Model == null)
                throw new InvalidOperationException("Le modèle de la finition ne doit pas être null!");
            
            else if (trim.Model.Brand == null)
                throw new InvalidOperationException("La marque du modèle de la finition ne doit pas être nulle!");
            
            else
            {
                //Recherche de l'existance du modèle
                Model? existingModel = null;                
                if(trim.ModelID != 0)                
                    existingModel = await _unitOfWork.ModelRepository.GetByIDAsync(trim.ModelID);
                
                else
                {
                    var modelsbyName = await _unitOfWork.ModelRepository.GetByNameAsync(trim.Model.ModelName);
                    if(modelsbyName != null)
                        existingModel = modelsbyName.SingleOrDefault(m => m.Brand.BrandName.ToUpper() == trim.Model.Brand.BrandName.ToUpper());
                    //Création du modèle si besoin
                    if (existingModel == null)                    
                       await _unitOfWork.ModelRepository.AddAsync(trim.Model);
                    
                    else
                    {
                        trim.ModelID = existingModel.ModelID;
                        trim.Model = existingModel;   
                    }
                }

                //Vérification que la finition n'existe pas déjà pour le modèle concerné
                if (await _unitOfWork.TrimRepository.ExistsByNameForModelAsync(trim.TrimName, trim.ModelID))
                    throw new InvalidOperationException($"La finition {trim.TrimName} existe déjà pour le modèle {trim.Model?.ModelName} de la marque {trim.Model?.Brand?.BrandName}");


                //Recherche de l'existance de la marque
                Brand? existingBrand = null;
                if(trim.Model.BrandID != 0)
                    existingBrand = await _unitOfWork.BrandRepository.GetByIDAsync(trim.Model.BrandID);
                else
                {
                    existingBrand = await _unitOfWork.BrandRepository.GetByNameAsync(trim.Model.Brand.BrandName);                    
                    //Création de la marque si besoin
                    if (existingBrand == null)
                        await _unitOfWork.BrandRepository.AddAsync(trim.Model.Brand);
                    else
                    {
                        trim.Model.BrandID = existingBrand.BrandID;
                        trim.Model.Brand = existingBrand;
                    }
                }
            }

            await _unitOfWork.TrimRepository.AddAsync(trim);
            await _unitOfWork.SaveChangesAsync();

            return trim;
        }
    }
}
