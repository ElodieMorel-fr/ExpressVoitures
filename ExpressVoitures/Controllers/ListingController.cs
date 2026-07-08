using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Services;
using ExpressVoitures.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ExpressVoitures.Controllers
{
    public class ListingController : Controller
    {
        private readonly IVehicleService _vehicleService;
        private readonly IPricingService _pricingService;
        public ListingController(IVehicleService vehicleService, IPricingService pricingService)
        {
            _vehicleService = vehicleService;
            _pricingService = pricingService;
        }
       

        [HttpGet]
        public async Task<IActionResult> Create(string vinCode)
        {

            (Vehicle? vehicle, string error) = await GetVehicle(vinCode);
            if (vehicle is null)
            {
                TempData["Error"] = $"Création de l'annonce impossible : {error}";
                return RedirectToAction(nameof(VehicleController),"Index");
            }

            ListingViewModel viewModel = MapToListingViewModel(vehicle);

            return View(viewModel);
        }

       


        #region Private methods
        private ListingViewModel MapToListingViewModel(Vehicle vehicle)
        {
            decimal? salePrice = _pricingService.GetSalePrice(vehicle.VehicleFile?.PurchasePrice, vehicle.VehicleFile?.RepairCost);
            var viewModel = new ListingViewModel()
            {
                VehicleFileID = vehicle.VehicleFile?.VehicleFileID,
                TrimName = vehicle.Trim?.TrimName ?? string.Empty,
                ModelName = vehicle.Trim?.Model?.ModelName ?? string.Empty,
                BrandName = vehicle.Trim?.Model?.Brand?.BrandName ?? string.Empty,
                SalePrice = salePrice?.ToString() ?? string.Empty,
                PhotoUrl = vehicle.VehicleFile?.Listing?.PhotoUrl ?? string.Empty,
                Description = vehicle.VehicleFile?.Listing?.Description ?? string.Empty,
            };
            
            return viewModel;
        }

        private async Task<(Vehicle? vehicle, string error)> GetVehicle(string vinCode)
        {
            Vehicle? vehicle = null;
            string error = string.Empty;

            if (string.IsNullOrWhiteSpace(vinCode))
            {
                error = "l'identifiant (code VIN) n'a pas été fourni!";
            }
            else
            {
                vehicle = await _vehicleService.GetByVINCodeAsync(vinCode);
                if (vehicle is null)
                {
                    error = $"la voiture n'a pas été trouvée en base (code VIN : {vinCode})";

                }
            }

            return (vehicle, error);

        }
        #endregion
    }
}
