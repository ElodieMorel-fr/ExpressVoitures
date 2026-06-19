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
        public async Task<IActionResult> Create(VehicleViewModel vehiculeToCreate)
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
        public async Task<IActionResult> Edit(VehicleViewModel vehiculeToUpdate)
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

            if (vehicleViewModel.Year != null)
                vehicle.Year = vehicleViewModel.Year.Value;

            if (vehicleViewModel.TrimID != null)
                vehicle.TrimID = vehicleViewModel.TrimID.Value;

            if (vehicleViewModel.PurchaseDate != null)
                vehicle.VehicleFile.PurchaseDate = vehicleViewModel.PurchaseDate.Value;

            if (vehicleViewModel.PurchasePrice != null)
                vehicle.VehicleFile.PurchasePrice = vehicleViewModel.PurchasePrice.Value;

            return vehicle;
            
        }
    }
}
