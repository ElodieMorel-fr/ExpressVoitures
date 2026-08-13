using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Services;
using ExpressVoitures.Models.ViewModels;
using ExpressVoitures.Models.ViewModels.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Web;

namespace ExpressVoitures.Controllers
{
    [Authorize(Roles = "Administrateur")]
    public class ListingController : Controller
    {
        private readonly IVehicleService _vehicleService;
        private readonly IPricingService _pricingService;
        private readonly IListingService _listingService;

        public ListingController(IVehicleService vehicleService, IPricingService pricingService, IListingService listingService)
        {
            _vehicleService = vehicleService;
            _pricingService = pricingService;
            _listingService = listingService;

        }


        [HttpGet]
        public async Task<IActionResult> Create(string vinCode)
        {

            (Vehicle? vehicle, string error) = await GetVehicleAsync(vinCode);
            if (vehicle is null)
            {
                TempData["Error"] = $"Création de l'annonce impossible : {error}";
                return RedirectToAction("Index","Vehicle");
            }

            ListingViewModel viewModel = MapToListingViewModel(vehicle);
            viewModel.ReturnController = "Vehicle";
            
            return View("CreateEdit",viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ListingViewModel viewModel)
        {
            //Validation côté serveur
            (bool isValid, string errorKey, string erroMessage) = ServerValidation(viewModel);
            if (!isValid)
            {
                ModelState.AddModelError(errorKey, erroMessage);
                return View("CreateEdit", viewModel);
            }

            if (ModelState.IsValid)
            {                
                try
                {  
                    await _listingService.CreateAsync(MapToListing(viewModel), viewModel.PhotoFile);
                    TempData["Success"] = $"Merci! Votre voiture '{viewModel.ToString()}' a bien été publiée";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Votre voiture '{viewModel.ToString()}' n'a pu être publiée : {ex.Message}";
                }

                return RedirectToAction("Index", viewModel.ReturnController);
            }
            return View("CreateEdit",viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int vehicleFileID, string returnController)
        {
            (Listing? listing, string error) = await GetListingAsync(vehicleFileID);            
            if (listing is null)
            {
                TempData["Error"] = $"Modification de l'annonce impossible : {error}";
                return RedirectToAction("Index", returnController);
            }
            ListingViewModel viewModel = MapToListingViewModel(listing);
            viewModel.FormAction = FormAction.Edit;
            viewModel.ReturnController = returnController;            
            return View("CreateEdit", viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ListingViewModel viewModel)
        {
            //Validation côté serveur
            (bool isValid, string errorKey, string erroMessage) =  ServerValidation(viewModel);
            if(!isValid)
            {
                ModelState.AddModelError(errorKey, erroMessage);
                return View("CreateEdit", viewModel);
            }

            if (ModelState.IsValid)
            {                
                try
                {
                    await _listingService.UpdateAsync(MapToListing(viewModel), viewModel.PhotoFile);
                    TempData["Success"] = $"Votre annonce '{viewModel.ToString()}' a bien été modifiée";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Votre annonce '{viewModel.ToString()}' n'a pas pu être modifiée : {ex.Message}";
                }

                return RedirectToAction("Index", viewModel.ReturnController);
            }
            return View("CreateEdit", viewModel);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<Listing> listings = await _listingService.GetAvailableReadyForSaleAsync();
            List<ListingViewModel> viewModels = new List<ListingViewModel>();
            foreach (var listing in listings)
            {
                viewModels.Add(MapToListingViewModel(listing));
            }

            return View(viewModels);

        }

        [HttpPost]
        public async Task<IActionResult> Unpublish(int vehicleFileID)
        {
            try
            {
                await _listingService.MarkUnavailableAsync(vehicleFileID);
            }
            catch (Exception ex)
            {

                TempData["Error"] = $"Impossible de retirer l'annonce : {ex.Message}";
            }

            return RedirectToAction("index");

        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Details(int vehicleFileID)
        {
            (Listing? listing, string error) = await GetListingAsync(vehicleFileID);
            if (listing is null)
            {
                TempData["Error"] = $"Détails de l'annonce impossible : {error}";
                return RedirectToAction("Index", "Listing");
            }

            ListingViewModel viewModel = MapToListingViewModel(listing);            
            return View("Details", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> DetailByVINCode(string vinCode)
        {

            (Vehicle? vehicle, string error) = await GetVehicleAsync(vinCode);
            if (vehicle is null)
            {
                TempData["Error"] = $"Détails de l'annonce impossible : {error}";
                return RedirectToAction("Index", "Vehicle");
            }

            ListingViewModel viewModel = MapToListingViewModel(vehicle);            
            viewModel.ReturnController = "Vehicle";
            return View("Details", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int vehicleFileID, string returnController)
        {
            (Listing? listing, string error) = await GetListingAsync(vehicleFileID);
            if (listing is null)
            {
                TempData["Error"] = $"Suppression de l'annonce impossible : {error}";
                return RedirectToAction("Index", returnController);
            }

            ListingViewModel viewModel = MapToListingViewModel(listing);
            viewModel.ReturnController = returnController;
            return View("Delete", viewModel);            
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(ListingViewModel viewModel)
        {
            bool? isDeleted = null;
            (Listing? listing, string error) = await GetListingAsync(viewModel.VehicleFileID??0);
            if (listing is null)
            {
                TempData["Error"] = $"Suppression de l'annonce '{viewModel.ToString()}' impossible : {error}";
                return RedirectToAction("Index", viewModel.ReturnController);
            }
                        
            try
            {
                isDeleted = await _listingService.DeleteAsync(listing);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", viewModel.ReturnController);
            }

            if (isDeleted is true)
                TempData["Success"] = $"Votre annonce '{listing.ToString()}' a bien été supprimée";
            else
                TempData["Error"] = $"Votre annonce '{listing.ToString()}' n'a pas pu être supprimée!";

            return RedirectToAction("Index", viewModel.ReturnController);

        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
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
                SalePrice = salePrice?.ToString("C") ?? string.Empty,
                PhotoUrl = vehicle.VehicleFile?.Listing?.PhotoUrl ?? null,
                Description = vehicle.VehicleFile?.Listing?.Description ?? string.Empty,
                IsAvailable = vehicle.VehicleFile?.Listing?.IsAvailable ?? true,
                Year = vehicle.Year.ToString()
            };

            return viewModel;
        }

        private ListingViewModel MapToListingViewModel(Listing listing)
        {
            decimal? salePrice = _pricingService.GetSalePrice(listing.VehicleFile?.PurchasePrice, listing.VehicleFile?.RepairCost);
            Vehicle? vehicle = listing.VehicleFile?.Vehicle;
            var viewModel = new ListingViewModel()
            {
                VehicleFileID = listing.VehicleFile?.VehicleFileID,
                TrimName = vehicle?.Trim?.TrimName ?? string.Empty,
                ModelName = vehicle?.Trim?.Model?.ModelName ?? string.Empty,
                BrandName = vehicle?.Trim?.Model?.Brand?.BrandName ?? string.Empty,
                SalePrice = salePrice?.ToString("C") ?? string.Empty,
                PhotoUrl = listing.VehicleFile?.Listing?.PhotoUrl ?? null,
                Description = listing.VehicleFile?.Listing?.Description ?? string.Empty,
                IsAvailable = listing.IsAvailable,
                Year = vehicle?.Year.ToString() ?? string.Empty
            };

            return viewModel;
        }

        private Listing MapToListing(ListingViewModel viewModel)
        {
            return new Listing()
            {
                VehicleFileID = viewModel.VehicleFileID??0,
                Description = viewModel.Description??string.Empty,
                PhotoUrl = viewModel.PhotoUrl,
                IsAvailable = viewModel.IsAvailable
            };
        }

        private async Task<(Vehicle? vehicle, string error)> GetVehicleAsync(string vinCode)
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

        private async Task<(Listing? listing, string error)> GetListingAsync(int vehicleFileID)
        {
            Listing? listing = null;
            string error = string.Empty;

            if (vehicleFileID == 0)
            {
                error = "l'identifiant n'a pas été fourni!";

            }
            else
            {
                listing = await _listingService.GetByVehicleIDAsync(vehicleFileID);
                if (listing is null)
                {
                    error = $"l'annonce n'a pas été trouvée en base (identifiant : {vehicleFileID})";
                }
            }
            return (listing, error);

        }

        private (bool isValid, string errorKey, string erroMessage) ServerValidation(ListingViewModel viewModel)
        {
            string message = string.Empty;
            string key = string.Empty;
            bool valid = true;

            if (viewModel.VehicleFileID is null || viewModel.VehicleFileID == 0)
            {
                valid = false;
                message = "Identifiant du dossier non transmis au contrôleur!";
            }

            else if(viewModel.PhotoFile is null && viewModel.PhotoUrl is null)
            {
                valid = false;
                key = "PhotoFile";
                message = "L'image est obligatoire";
            }

            else if (viewModel.PhotoFile is not null && !viewModel.PhotoFile.ContentType.StartsWith("image"))
            {
                valid = false;
                key = "PhotoFile";
                message = "Merci de sélectionner un fichier image";
            }

            return (valid, key, message);
        }
        #endregion
    }
}
