using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace ExpressVoitures.Models.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IUnitOfWork _unitOfWork;
        public VehicleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Vehicle> AddAsync(Vehicle vehicle)
        {
            if (vehicle == null)
                throw new InvalidOperationException("Impossible d'ajouter le véhicule : vehicle est null!");
            else if(vehicle.VINCode.IsNullOrEmpty())
                throw new InvalidOperationException("Impossible d'ajouter le véhicule car le code VIN n'est pas renseigné!");

            var vehicleWithSameVINCode = await _unitOfWork.VehicleRepository.GetByVINCodeAsync(vehicle.VINCode);
            if(vehicleWithSameVINCode != null)
                throw new InvalidOperationException($"Impossible d'ajouter le véhicule car le code VIN {vehicle.VINCode} existe déjà pour un autre véhicule!");

            //Récupération de la finition, du modèle et de la marque          
            try
            {
                vehicle.Trim = await GetTrim(vehicle.TrimID);                
                vehicle.Trim.Model = await GetModel(vehicle.Trim.ModelID);
                vehicle.Trim.Model.Brand = await GetBrand(vehicle.Trim.Model.BrandID);                

            }
            catch (Exception ex)
            {

                throw new Exception($"Impossible d'ajouter le véhicule {vehicle.ToString()} : {ex.Message}");
            }

            await _unitOfWork.VehicleRepository.AddAsync(vehicle);
            await _unitOfWork.SaveChangesAsync();

            return vehicle;
        }

        private async Task<Trim> GetTrim(int TrimID)
        {
            var existingTrim = await _unitOfWork.TrimRepository.GetByIDAsync(TrimID);
            if (existingTrim == null)
                throw new InvalidOperationException($"La finition d'identifiant {TrimID} n'a pas été trouvée en base!");

            return existingTrim;
            
        }

        private async Task<Model> GetModel(int ModelID)
        {
            var existingModel = await _unitOfWork.ModelRepository.GetByIDAsync(ModelID);
            if (existingModel == null)
                throw new InvalidOperationException($"Le modèle d'identifiant {ModelID} n'a pas été trouvé en base!");

            return existingModel;

        }

        private async Task<Brand> GetBrand(int BrandID)
        {
            var existingBrand = await _unitOfWork.BrandRepository.GetByIDAsync(BrandID);
            if (existingBrand == null)
                throw new InvalidOperationException($"La marque d'identifiant {BrandID} n'a pas été trouvée en base!");

            return existingBrand;

        }
    }
}
