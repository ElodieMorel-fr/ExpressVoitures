using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Services;
using ExpressVoitures.Models.ViewModels;
using ExpressVoitures.Models.ViewModels.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ExpressVoitures.Controllers
{
    public class ListingController : Controller
    {
        private readonly IVehicleService _vehicleService;
        private readonly IPricingService _pricingService;
        private readonly IListingService _listingService;
        IWebHostEnvironment _webEnvironment;

        public ListingController(IVehicleService vehicleService, IPricingService pricingService, IListingService listingService, IWebHostEnvironment environment)
        {
            _vehicleService = vehicleService;
            _pricingService = pricingService;
            _listingService = listingService;
            _webEnvironment = environment;
            
        }
       

        [HttpGet]
        public async Task<IActionResult> Create(string vinCode)
        {

            (Vehicle? vehicle, string error) = await GetVehicle(vinCode);
            if (vehicle is null)
            {
                TempData["Error"] = $"Création de l'annonce impossible : {error}";
                return RedirectToAction("Index","Vehicle");
            }

            ListingViewModel viewModel = MapToListingViewModel(vehicle);

            return View("CreateEdit",viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ListingViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                if (viewModel.VehicleFileID is null || viewModel.VehicleFileID == 0)
                {
                    ModelState.AddModelError(string.Empty, "Identifiant du dossier non transmis au contrôleur!");
                    return View("CreateEdit",viewModel);
                }

                if (viewModel.PhotoFile is not null)
                {
                    if (viewModel.PhotoFile.ContentType.StartsWith("image"))
                    {
                        viewModel.PhotoUrl = await uploadFileAsync(viewModel.PhotoFile);
                    }
                    else
                    {
                        ModelState.AddModelError("PhotoFile", "Merci de sélectionner un fichier image");
                        return View("CreateEdit",viewModel);
                    }

                }
                try
                {
                    await _listingService.CreateAsync(MapToListing(viewModel));
                    TempData["Success"] = "L'annonce a été créée avec succès";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"L'annonce n'a pu être créée : {ex.Message}";
                }
                
                return RedirectToAction("Index", "Vehicle");
            }
            return View("CreateEdit",viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string vinCode)
        {

            (Vehicle? vehicle, string error) = await GetVehicle(vinCode);
            if (vehicle is null)
            {
                TempData["Error"] = $"Modification de l'annonce impossible : {error}";
                return RedirectToAction("Index", "Vehicle");
            }

            ListingViewModel viewModel = MapToListingViewModel(vehicle);
            viewModel.FormAction = FormAction.Edit;

            return View("CreateEdit", viewModel);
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

        private Listing MapToListing(ListingViewModel viewModel)
        {
            return new Listing()
            {
                VehicleFileID = viewModel.VehicleFileID??0,
                Description = viewModel.Description??string.Empty,
                PhotoUrl = viewModel.PhotoUrl,
                IsAvailable = true                
            };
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

        /// <summary>
        /// Upload le fichier image sur le serveur et renvoi l'URL publique permettant d'y accéder
        /// </summary>
        /// <param name="fileToUpload">fichier image</param>
        /// <returns>URL publique permettant d'accéder à l'image</returns>
        private async Task<string> uploadFileAsync(IFormFile fileToUpload)
        {
            //Création du dossier si besoin
            string directoryName = "images";
            string pathDirectory = Path.Combine(_webEnvironment.WebRootPath, directoryName);
            if (!Directory.Exists(pathDirectory))
            {
                Directory.CreateDirectory(pathDirectory);
            }

            //Copie du fichier sur le serveur
            string fileName = $"{Guid.NewGuid()}{Path.GetExtension(fileToUpload.FileName)}";
            using (FileStream photoStream = new FileStream(Path.Combine(pathDirectory, fileName), FileMode.Create))
            {
                await fileToUpload.CopyToAsync(photoStream);
                
            }                
            
            return $"/{directoryName}/{fileName}";
        }
        #endregion
    }
}
