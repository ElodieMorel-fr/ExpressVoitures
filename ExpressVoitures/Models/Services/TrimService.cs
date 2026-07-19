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

            if (trim.Model == null && trim.ModelID == 0)
                throw new InvalidOperationException("Le modèle de la finition ne doit pas être null!");

            else if (trim.Model is not null && trim.Model.Brand == null)
                throw new InvalidOperationException("La marque du modèle de la finition ne doit pas être nulle!");

            else
            {
                //Recherche de l'existance du modèle
                Model? existingModel = null;
                if (trim.ModelID != 0)
                    existingModel = await _unitOfWork.ModelRepository.GetByIDAsync(trim.ModelID);

                else if (trim.Model is not null)
                {
                    var modelsbyName = await _unitOfWork.ModelRepository.GetByNameAsync(trim.Model.ModelName);
                    if (modelsbyName != null)
                        existingModel = modelsbyName.SingleOrDefault(m => m.Brand.BrandName.ToUpper() == trim.Model.Brand.BrandName.ToUpper());
                    //Création du modèle si besoin
                    if (existingModel == null)
                    {
                        //Recherche de l'existance de la marque
                        Brand? existingBrand = null;
                        if (trim.Model.BrandID != 0)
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
                        await _unitOfWork.ModelRepository.AddAsync(trim.Model);
                    }
                    else
                    {
                        trim.ModelID = existingModel.ModelID;
                        trim.Model = existingModel;
                    }
                }

                //Vérification que la finition n'existe pas déjà pour le modèle concerné
                if (trim.ModelID > 0)
                {
                    if (await _unitOfWork.TrimRepository.ExistsByNameForModelAsync(trim.TrimName, trim.ModelID))
                        throw new InvalidOperationException($"La finition {trim.TrimName} existe déjà pour le modèle {trim.Model?.ModelName} de la marque {trim.Model?.Brand?.BrandName}");
                }

            }

            await _unitOfWork.TrimRepository.AddAsync(trim);
            await _unitOfWork.SaveChangesAsync();

            return trim;
        }

        public async Task<Trim> UpdateAsync(Trim trim)
        {
            //Récupération des données en base pour la finition
            Trim? existingTrim;
            if (trim == null)
                throw new InvalidOperationException("Impossible de modifier la finition : trim est null!");
            else if (trim.TrimID == 0)
                throw new InvalidOperationException("Impossible de modifier une finition dont l'identifiant est à 0!");
            else
            {
                existingTrim = await _unitOfWork.TrimRepository.GetByIDAsync(trim.TrimID);
                if (existingTrim == null)
                    throw new InvalidOperationException($"Impossible de modifier la finition car celle-ci n'a pas été trouvée en base (identifiant {trim.TrimID}) !");
            }

            //Récupération des données en base du modèle
            Model? existingModel;
            if (trim.ModelID == 0)
                throw new InvalidOperationException("Impossible de modifier la finition dont l'identifiant du modèle est à 0!");
            else
            {
                existingModel = await _unitOfWork.ModelRepository.GetByIDAsync(trim.ModelID);
                if (existingModel == null)
                    throw new InvalidOperationException($"Impossible de modifier la finition {trim.TrimName} car le modèle associé n'a pas été trouvée en base (identifiant du model {trim.ModelID}) !");                

            }

            //Si le nom de la finition a évolué, on vérifie que ce nouveau nom de finition n'existe pas déjà pour le modèle
            if (existingTrim.TrimName != trim.TrimName)
            {
                if (await _unitOfWork.TrimRepository.ExistsByNameForModelAsync(trim.TrimName, trim.ModelID))
                    throw new InvalidOperationException($"La finition {trim.TrimName} existe déjà pour le modèle d'identifiant {trim.ModelID}!");

            }

            //Récupération des données en base de la marque
            Brand? existingBrand;
            if (existingModel.BrandID == 0)
                throw new InvalidOperationException($"Impossible de modifier la finition car la marque associée au modèle (identifiant {trim.TrimID}) n'est pas renseigné!");
            else
            {
                existingBrand = await _unitOfWork.BrandRepository.GetByIDAsync(existingModel.BrandID);
                if(existingBrand == null)
                    throw new InvalidOperationException($"Impossible de modifier la finition {trim.TrimName} car la marque du modèle associé n'a pas été trouvée en base (identifiant du model {trim.ModelID}, identifiant de la marque {trim.Model.BrandID}) !");
            }

            //Pour simplifier le fonctionnement, la modification des données du modèle n'est pas acceptée ici!
            if(trim.Model is not null)
            {
                if (!trim.Model.Equals(existingModel) || !trim.Model.Brand.Equals(existingBrand))
                    throw new InvalidOperationException($"Impossible de modifier les données du modèle ici!");
            }
            
            existingTrim.TrimName = trim.TrimName;
            existingTrim.ModelID = trim.ModelID;
            _unitOfWork.TrimRepository.Update(existingTrim);

            await _unitOfWork.SaveChangesAsync();

            return existingTrim;
        }

        public async Task<bool> DeleteAsync(Trim trim)
        {
            Trim? existingTrim;
            if (trim == null)
                throw new InvalidOperationException("Impossible de supprimer la finition : trim est null!");
            else if (trim.TrimID == 0)
                throw new InvalidOperationException("Impossible de supprimer une finition dont l'identifiant est à 0!");
            else          
                existingTrim = await _unitOfWork.TrimRepository.GetByIDAsync(trim.TrimID);
                                
            if (existingTrim == null)
                return false;

            //Gestion de la suppression du modèle si besoin
            var otherTrimsForModel = await _unitOfWork.TrimRepository.GetByModelIDAsync(existingTrim.ModelID);
            if (!otherTrimsForModel.Any(t => t.TrimID != trim.TrimID))
            {
                var existingModel = await _unitOfWork.ModelRepository.GetByIDAsync(trim.ModelID);
                if(existingModel != null)
                {
                    _unitOfWork.ModelRepository.Remove(existingModel);

                    //Gestion de la suppression de la marque si besoin
                    var otherModelsForBrand = await _unitOfWork.ModelRepository.GetByBrandIDAsync(existingModel.BrandID);
                    if(!otherModelsForBrand.Any(m => m.ModelID != existingModel.ModelID))
                    {
                        var existingBrand = await _unitOfWork.BrandRepository.GetByIDAsync(existingModel.BrandID);
                        if(existingBrand != null)
                            _unitOfWork.BrandRepository.Remove(existingBrand);
                    }

                }

            }

            _unitOfWork.TrimRepository.Remove(existingTrim);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<Trim>> GetByModelIDAsync(int modelID)
        {            
            return (await _unitOfWork.TrimRepository.GetByModelIDAsync(modelID)).OrderBy(t => t.TrimName);
        }

        public async Task<Trim?> GetByTrimIDAsync(int trimID)
        {
            return await _unitOfWork.TrimRepository.GetByIDAsync(trimID);
        }
    }
}
