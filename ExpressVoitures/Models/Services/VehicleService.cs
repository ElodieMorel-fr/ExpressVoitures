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

        public async Task<Vehicle> CreateAsync(Vehicle vehicle)
        {
            if (vehicle == null)
                throw new InvalidOperationException("Impossible de créer la voiture : vehicle est null!");
            else if(vehicle.VINCode.IsNullOrEmpty())
                throw new InvalidOperationException("Impossible de créer la voiture car le code VIN n'est pas renseigné!");

            var vehicleWithSameVINCode = await _unitOfWork.VehicleRepository.GetByVINCodeAsync(vehicle.VINCode);
            if(vehicleWithSameVINCode != null)
                throw new InvalidOperationException($"Impossible de créer la voiture car le code VIN {vehicle.VINCode} existe déjà pour un autre véhicule!");

            //Récupération de la finition, du modèle et de la marque          
            try
            {
                vehicle.Trim = await GetTrim(vehicle.TrimID);
                vehicle.Trim.Model = await GetModel(vehicle.Trim.ModelID);
                vehicle.Trim.Model.Brand = await GetBrand(vehicle.Trim.Model.BrandID);

            }
            catch (Exception ex)
            {

                throw new Exception($"Impossible de créer la voiture {vehicle.ToString()} : {ex.Message}");
            }

            await _unitOfWork.VehicleFileRepository.AddAsync(vehicle.VehicleFile);
            await _unitOfWork.VehicleRepository.AddAsync(vehicle);
            await _unitOfWork.SaveChangesAsync();

            return vehicle;
        }

        public async Task<Vehicle> UpdateAsync(Vehicle vehicle)
        {
            //Vérifications avant modification
            if (vehicle == null)
                throw new InvalidOperationException("Impossible de modifier la voiture : vehicle est null!");
            else if (vehicle.VINCode.IsNullOrEmpty())
                throw new InvalidOperationException("Impossible de modifier la voiture car elle ne peut être identifiée : le code VIN n'est pas renseigné!");

            var existingVehicle = await _unitOfWork.VehicleRepository.GetByVINCodeAsync(vehicle.VINCode);
            if(existingVehicle == null)
                throw new InvalidOperationException($"Impossible de modifier la voiture : code VIN {vehicle.VINCode} introuvable!");
                        
            if(vehicle.TrimID == 0)
                throw new InvalidOperationException($"Impossible de modifier la voiture : l'identifiant de finition doit être différent de 0!");
            else if(vehicle.TrimID != existingVehicle.TrimID)
            {
                var otherTrim = await _unitOfWork.TrimRepository.GetByIDAsync(vehicle.TrimID);
                if (otherTrim == null)
                    throw new InvalidOperationException($"Impossible de modifier la voiture car la nouvelle finition n'a pas été trouvée en base");
               
            }

            //Gestion du dossier
            existingVehicle.VehicleFile.PurchaseDate = vehicle.VehicleFile.PurchaseDate;
            existingVehicle.VehicleFile.PurchasePrice = vehicle.VehicleFile.PurchasePrice;
            existingVehicle.VehicleFile.RepairDetails = vehicle.VehicleFile.RepairDetails;
            existingVehicle.VehicleFile.RepairCost = vehicle.VehicleFile.RepairCost;
            existingVehicle.VehicleFile.SaleAvailabilityDate = vehicle.VehicleFile.SaleAvailabilityDate;
            existingVehicle.VehicleFile.SaleDate = vehicle.VehicleFile.SaleDate;
            _unitOfWork.VehicleFileRepository.Update(existingVehicle.VehicleFile);

            //Gestion du véhicule
            existingVehicle.TrimID = vehicle.TrimID;
            existingVehicle.Year = vehicle.Year;
            _unitOfWork.VehicleRepository.Update(existingVehicle);
            await _unitOfWork.SaveChangesAsync();

            return existingVehicle;
        }

        public async Task<bool> DeleteAsync(Vehicle vehicle)
        {
            if (vehicle == null)
                throw new InvalidOperationException("Impossible de supprimer la voiture : vehicle est null!");
            else if (vehicle.VINCode.IsNullOrEmpty())
                throw new InvalidOperationException("Impossible de supprimer la voiture car elle ne peut être identifiée : le code VIN n'est pas renseigné!");

            var existingVehicle = await _unitOfWork.VehicleRepository.GetByVINCodeAsync(vehicle.VINCode);
            if (existingVehicle == null)
                return false;

            //Récupération si besoin de l'annonce liée
            if (existingVehicle.VehicleFile.Listing == null)
            {
                var existingListing = await _unitOfWork.ListingRepository.GetByIDAsync(existingVehicle.VehicleFile.VehicleFileID);
                if (existingListing != null)                 
                    existingVehicle.VehicleFile.Listing = existingListing;
            }

            if (existingVehicle.VehicleFile.Listing != null)
                throw new InvalidOperationException($"Impossible de supprimer la voiture '{vehicle.ToString()}' car une annonce existe");


            //Suppression du dossier et de l'annonce liés au véhicule si necessaire
            if (existingVehicle.VehicleFile.Listing != null)
            {
                _unitOfWork.ListingRepository.Remove(existingVehicle.VehicleFile.Listing);
            }
            _unitOfWork.VehicleFileRepository.Remove(existingVehicle.VehicleFile);


            _unitOfWork.VehicleRepository.Remove(existingVehicle);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<List<Vehicle>> GetAllVehiclesInInventoryAsync()
        {
            var vehicles = await _unitOfWork.VehicleRepository.GetAllAsync();
            return vehicles.OrderByDescending(v => v.VehicleFile.PurchaseDate).ToList();

        }

        public async Task<Vehicle?> GetByVINCodeAsync(string vin)
        {
            return await _unitOfWork.VehicleRepository.GetByVINCodeAsync(vin);
        }

        #region Private methods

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


        #endregion


    }
}
