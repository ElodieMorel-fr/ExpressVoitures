using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Services;
using ExpressVoitures.Models.ViewModels;
using ExpressVoitures.Models.ViewModels.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpressVoitures.Controllers
{
    [Authorize(Roles = "Administrateur")]
    public class VehicleController : Controller
    {
        private readonly IVehicleService _vehicleService;
        private readonly IBrandService _brandService;
        private readonly IModelService _modelService;
        private readonly ITrimService _trimService;
        private readonly IPricingService _pricingService;

        public VehicleController(IVehicleService vehicleService, IBrandService brandService, IModelService modelService, ITrimService trimService, IPricingService pricingService)
        {
            _vehicleService = vehicleService;
            _brandService = brandService;
            _modelService = modelService;
            _trimService = trimService;
            _pricingService = pricingService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<Vehicle> vehicles = await _vehicleService.GetAllVehiclesInInventoryAsync();
            List<VehicleViewModel> vehicleViewModels = new List<VehicleViewModel>();
            vehicles.ForEach(v => vehicleViewModels.Add(new VehicleViewModel(v, _pricingService.GetSalePrice(v.VehicleFile?.PurchasePrice, v.VehicleFile?.RepairCost))));

            return View(vehicleViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vehicle = new Vehicle();
            IEnumerable<Brand> brands = await _brandService.GetAllAsync();
            return View("CreateEdit",new VehicleFormViewModel(vehicle, brands, null, null));
        }

        [HttpPost]
        public async Task<IActionResult> Create(VehicleFormViewModel vehiculeToCreate)
        {            
            if (ModelState.IsValid)
            {
                Vehicle newVehicle = MapToVehicleEntity(vehiculeToCreate);
                try
                {
                    await _vehicleService.CreateAsync(newVehicle);
                    TempData["Success"] = $"Votre voiture '{newVehicle.ToString()}' a bien été créée";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);

                }

            }
            vehiculeToCreate.FormAction = FormAction.Create;
            vehiculeToCreate.SalePrice = _pricingService.GetSalePrice(vehiculeToCreate.PurchasePrice??string.Empty, vehiculeToCreate.RepairCost??string.Empty);
            await LoadSelectListsAsync(vehiculeToCreate);
            return View("CreateEdit", vehiculeToCreate);
                       
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string vinCode)
        {
            if (string.IsNullOrWhiteSpace(vinCode))
            {
                TempData["Error"] = "Modification impossible : le code VIN n'a pas été fourni!";
                return RedirectToAction(nameof(Index));
            }                
           
            Vehicle? vehicle = await _vehicleService.GetByVINCodeAsync(vinCode);
            if (vehicle is null)
            {
                TempData["Error"] = $"La voiture n'a pas été trouvée en base (code VIN : {vinCode})";
                return RedirectToAction(nameof(Index));
            }               
            
            IEnumerable<Brand> brands = await _brandService.GetAllAsync();
            IEnumerable<Model> models = await _modelService.GetByBrandIDAsync(vehicle.Trim.Model.BrandID);
            IEnumerable<Trim> trims = await _trimService.GetByModelIDAsync(vehicle.Trim.ModelID);
            decimal? salePrice = _pricingService.GetSalePrice(vehicle.VehicleFile?.PurchasePrice, vehicle.VehicleFile?.RepairCost);
            return View("CreateEdit",new VehicleFormViewModel(vehicle, brands, models, trims,FormAction.Edit, salePrice));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(VehicleFormViewModel vehiculeToUpdate)
        {
            Vehicle? updatedVehicle = null;
            if (ModelState.IsValid)
            {
                try
                {
                    Vehicle vehicleWithUpdate = MapToVehicleEntity(vehiculeToUpdate);
                    updatedVehicle = await _vehicleService.UpdateAsync(vehicleWithUpdate);
                    TempData["Success"] = $"Votre voiture '{updatedVehicle.ToString()}' a bien été modifiée";
                    return RedirectToAction(nameof(Index));                    
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
                
            }

            vehiculeToUpdate.FormAction = FormAction.Edit;
            vehiculeToUpdate.SalePrice = _pricingService.GetSalePrice(vehiculeToUpdate.PurchasePrice ?? string.Empty, vehiculeToUpdate.RepairCost ?? string.Empty);
            await LoadSelectListsAsync(vehiculeToUpdate);
            return View("CreateEdit", vehiculeToUpdate);

        }

        [HttpGet]
        public async Task<IActionResult> Delete(string vinCode)
        {
            if (string.IsNullOrWhiteSpace(vinCode))
            {
                TempData["Error"] = "Suppression impossible : le code VIN n'a pas été fourni!";
                return RedirectToAction(nameof(Index));
            }

            Vehicle? vehicle = await _vehicleService.GetByVINCodeAsync(vinCode);
            if (vehicle is null)
            {
                TempData["Error"] = $"La voiture n'a pas été trouvée en base (code VIN : {vinCode})";
                return RedirectToAction(nameof(Index));
            }

            decimal? salePrice = _pricingService.GetSalePrice(vehicle.VehicleFile?.PurchasePrice, vehicle.VehicleFile?.RepairCost);
            return View("Delete", new VehicleViewModel(vehicle, salePrice));
        }

        [HttpPost]        
        public async Task<IActionResult> DeleteConfirmed(string vinCode)
        {
            bool? isDeletedVehicle = null;
            if (string.IsNullOrWhiteSpace(vinCode))
            {
                TempData["Error"] = "Suppression impossible : le code VIN n'a pas été fourni!";
                return RedirectToAction(nameof(Index));
            }

            Vehicle? vehiculeToRemove = await _vehicleService.GetByVINCodeAsync(vinCode);
            if (vehiculeToRemove is null)
            {
                TempData["Error"] = $"La voiture n'a pas été trouvée en base (code VIN : {vinCode})";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                isDeletedVehicle = await _vehicleService.DeleteAsync(vehiculeToRemove);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            
            if(isDeletedVehicle is true)
                TempData["Success"] = $"Votre voiture '{vehiculeToRemove.ToString()}' a bien été supprimée";
            else if (isDeletedVehicle is false)
                TempData["Error"] = $"Votre voiture '{vehiculeToRemove.ToString()}' n'a pas pu être supprimée!";

            return RedirectToAction(nameof(Index));
            
            

        }

        [HttpGet]
        public async Task<IActionResult> Details(string vinCode)
        {
            if (string.IsNullOrWhiteSpace(vinCode))
            {
                TempData["Error"] = "Visualisation des détails impossible : le code VIN n'a pas été fourni!";
                return RedirectToAction(nameof(Index));
            }

            Vehicle? vehicle = await _vehicleService.GetByVINCodeAsync(vinCode);
            if (vehicle is null)
            {
                TempData["Error"] = $"La voiture n'a pas été trouvée en base (code VIN : {vinCode})";
                return RedirectToAction(nameof(Index));
            }

            decimal? salePrice = _pricingService.GetSalePrice(vehicle.VehicleFile?.PurchasePrice, vehicle.VehicleFile?.RepairCost);
            return View( new VehicleViewModel(vehicle, salePrice));
        }

        #region AJAX
        [HttpGet]
        public IActionResult GetSalePrice(string purchasePrice, string repairCost)
        {   
            decimal? salePrice = _pricingService.GetSalePrice(purchasePrice, repairCost);
            return Json(salePrice is not null ? salePrice.ToString() : string.Empty);

        }
        #endregion

        #region private methods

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
            if (!string.IsNullOrEmpty(vehicleFormViewModel.PurchasePrice) && decimal.TryParse(vehicleFormViewModel.PurchasePrice, out decimal price))
                vehicle.VehicleFile.PurchasePrice = price;
            if (!string.IsNullOrEmpty(vehicleFormViewModel.RepairCost) && decimal.TryParse(vehicleFormViewModel.RepairCost, out decimal cost))
                vehicle.VehicleFile.RepairCost = cost;
            return vehicle;
        }

        private async Task LoadSelectListsAsync(VehicleFormViewModel vehicleFormViewModel)
        {
            IEnumerable<Brand> brands = await _brandService.GetAllAsync();
            IEnumerable<Model>? models = null;
            if (vehicleFormViewModel.SelectedBrandID is not null)
                models = await _modelService.GetByBrandIDAsync(vehicleFormViewModel.SelectedBrandID.Value);
            IEnumerable<Trim>? trims = null;
            if (vehicleFormViewModel.SelectedModelID is not null)
                trims = await _trimService.GetByModelIDAsync(vehicleFormViewModel.SelectedModelID.Value);
            vehicleFormViewModel.LoadSelectLists(brands, models, trims);
        }

        #endregion

    }
}
