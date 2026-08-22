using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Services;
using ExpressVoitures.Models.ViewModels;
using ExpressVoitures.Models.ViewModels.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpressVoitures.Controllers
{
    [Authorize(Roles ="Administrateur")]
    public class BrandController : Controller
    {
        private readonly IBrandService _brandService;

        public BrandController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<Brand> brands = await _brandService.GetAllAsync();
            var viewModel = new SettingListViewModel();            
            foreach (var brand in brands)
            {
                viewModel.SettingItems.Add(new SettingListViewModel.SettingItem() { Id = brand.BrandID, Name = brand.BrandName });
            }

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View("CreateEdit",new SettingViewModel() { FormAction=FormAction.Create });
        }

        [HttpPost]
        public async Task<IActionResult> Create(SettingViewModel viewModel)
        {
            if(ModelState.IsValid)
            {
                try
                {
                    await _brandService.CreateAsync(MapToSettingViewModel(viewModel));
                    TempData["Success"] = $"La marque '{viewModel.Name}' a été créée avec succès";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);                      
                }
            }
            viewModel.FormAction = FormAction.Create;
            return View("CreateEdit", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int brandID)
        {
            Brand? brand = await _brandService.GetByBrandIDAsync(brandID);
            if(brand is null)
            {
                TempData["Error"] = "La marque n'a pas été trouvée en base!";
                return RedirectToAction("Index");
            }
            SettingViewModel viewModel = MapToSettingViewModel(brand);
            viewModel.FormAction = FormAction.Edit;

           return View("CreateEdit", viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(SettingViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _brandService.UpdateAsync(MapToSettingViewModel(viewModel));
                    TempData["Success"] = $"La marque '{viewModel.Name}' a été modifiée avec succès";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            viewModel.FormAction = FormAction.Edit;
            return View("CreateEdit", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int brandID)
        {
            Brand? brand = await _brandService.GetByBrandIDAsync(brandID);
            if (brand is null)
            {
                TempData["Error"] = "La marque n'a pas été trouvée en base!";
                return RedirectToAction("Index");
            }
            SettingViewModel viewModel = MapToSettingViewModel(brand);            

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int brandID)
        {
            bool isDeleted;
            string brandName = string.Empty;
            Brand? brand = await _brandService.GetByBrandIDAsync(brandID);
            if (brand is null)
            {
                TempData["Error"] = "Suppression impossible : la marque n'a pas été trouvée en base!";
                return RedirectToAction("Index");
            }

            brandName = brand.BrandName;
            try
            {
                isDeleted = await _brandService.DeleteAsync(brand);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
            
            if (isDeleted is true)
                TempData["Success"] = $"La marque '{brandName}' a été supprimée avec succès";
            else
                TempData["Error"] = $"La marque '{brandName}' n'a pas pu être supprimée!";

            return RedirectToAction(nameof(Index));

        }

        #region private methods
        private SettingViewModel MapToSettingViewModel(Brand brand)
        {
            return new SettingViewModel()
            {
                Id = brand.BrandID,
                Name = brand.BrandName
            };
        }

        private Brand MapToSettingViewModel(SettingViewModel viewModel)
        {
            return new Brand(){
                BrandID = viewModel.Id,
                BrandName = viewModel.Name
            };
        }

        #endregion
    }
}
