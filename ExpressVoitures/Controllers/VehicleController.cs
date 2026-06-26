using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Services;
using ExpressVoitures.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ExpressVoitures.Controllers
{
    public class VehicleController : Controller
    {
        private readonly IVehicleService _vehicleService;

        public VehicleController(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;
                
        }

       [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<Vehicle> vehicles = await _vehicleService.GetAllVehiclesInInventoryAsync();
            List<VehicleViewModel> vehicleViewModels = new List<VehicleViewModel>();
            vehicles.ForEach(v => vehicleViewModels.Add(new VehicleViewModel(v)));

            return View(vehicleViewModels);
        }


        [HttpPost]
        public async Task<IActionResult> Create(VehicleFormViewModel vehiculeToCreate)
        {
            Vehicle? createdVehicle = null;
            if (ModelState.IsValid)
            {
                Vehicle newVehicle = MapToVehicleEntity(vehiculeToCreate);
                createdVehicle = await _vehicleService.CreateAsync(newVehicle);
                return Ok(createdVehicle);
            }

            return BadRequest(ModelState);

        }


        [HttpPost]
        public async Task<IActionResult> Edit(VehicleFormViewModel vehiculeToUpdate)
        {
            Vehicle? updatedVehicle = null;
            if (ModelState.IsValid)
            {
                Vehicle vehicleWithUpdate = MapToVehicleEntity(vehiculeToUpdate);
                updatedVehicle = await _vehicleService.UpdateAsync(vehicleWithUpdate);
                return Ok(updatedVehicle);
            }

            return BadRequest(ModelState);

        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(VehicleViewModel vehicle)
        {
            bool? isDeletedVehicle = null;
            if (ModelState.IsValid)
            {
                Vehicle vehiculeToRemove = MapToVehicleEntity(vehicle);
                isDeletedVehicle = await _vehicleService.DeleteAsync(vehiculeToRemove);
                return Ok(isDeletedVehicle);
            }

            return BadRequest(ModelState);

        }

        private Vehicle MapToVehicleEntity(VehicleViewModel vehicleViewModel)
        {
            Vehicle vehicle = new Vehicle()
            {
                VINCode = vehicleViewModel.VINCode,
                VehicleFile = new VehicleFile()
                {
                    VINCode = vehicleViewModel.VINCode,
                    RepairDetails = vehicleViewModel.RepairDetails,
                    RepairCost = vehicleViewModel.RepairCost,
                    SaleAvailabilityDate = vehicleViewModel.SaleAvailabilityDate,
                    SaleDate = vehicleViewModel.SaleDate
                }
            };

            vehicle.Year = vehicleViewModel.Year;

            vehicle.TrimID = vehicleViewModel.TrimID;

            if (vehicleViewModel.PurchaseDate != null)
                vehicle.VehicleFile.PurchaseDate = vehicleViewModel.PurchaseDate.Value;

            if (vehicleViewModel.PurchasePrice != null)
                vehicle.VehicleFile.PurchasePrice = vehicleViewModel.PurchasePrice.Value;

            return vehicle;
            
        }

        private Vehicle MapToVehicleEntity(VehicleFormViewModel vehicleFormViewModel)
        {
            Vehicle vehicle = new Vehicle()
            {
                VINCode = vehicleFormViewModel.VINCode,
                VehicleFile = new VehicleFile()
                {
                    VINCode = vehicleFormViewModel.VINCode,
                    RepairDetails = vehicleFormViewModel.RepairDetails,
                    RepairCost = vehicleFormViewModel.RepairCost,
                    SaleAvailabilityDate = vehicleFormViewModel.SaleAvailabilityDate,
                    SaleDate = vehicleFormViewModel.SaleDate
                }
            };
            if (vehicleFormViewModel.Year != null)
                vehicle.Year = vehicleFormViewModel.Year.Value;
            if (vehicleFormViewModel.SelectedTrimID != null)
                vehicle.TrimID = vehicleFormViewModel.SelectedTrimID.Value;
            if (vehicleFormViewModel.PurchaseDate != null)
                vehicle.VehicleFile.PurchaseDate = vehicleFormViewModel.PurchaseDate.Value;
            if (vehicleFormViewModel.PurchasePrice != null)
                vehicle.VehicleFile.PurchasePrice = vehicleFormViewModel.PurchasePrice.Value;
            return vehicle;
        }

    }
}
