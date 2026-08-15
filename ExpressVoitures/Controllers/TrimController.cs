using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Services;
using ExpressVoitures.Models.ViewModels;
using ExpressVoitures.Models.ViewModels.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpressVoitures.Controllers
{
    [Authorize(Roles = "Administrateur")]
    public class TrimController : Controller
    {
        private readonly ITrimService _trimService;
        private readonly IModelService _modelService;
        private readonly IBrandService _brandService;
        public TrimController(ITrimService trimService, IModelService modelService, IBrandService brandService)
        {
            _trimService = trimService;
            _modelService = modelService;
            _brandService = brandService;

        }
                

        [HttpGet]
        public async Task<IActionResult> GETTrimsByModelID(int modelID)
        {
            IEnumerable<Trim> trims = await _trimService.GetByModelIDAsync(modelID);
            return Json(trims);
            
        }

        public async Task<IActionResult> Index(int modelID)
        {
            SettingListViewModel viewModel = new SettingListViewModel();
            Model? modelParent = await GetModelAsync(modelID);
            if (modelParent is not null)
            {                
                IEnumerable<Trim> trims = await _trimService.GetByModelIDAsync(modelID);
                viewModel = new SettingListViewModel() { ParentID = modelParent.ModelID, ParentName = modelParent.ModelName };
                foreach (var trim in trims)
                {
                    viewModel.Settings.Add(MapToSettingViewModel(trim));
                }
                await LoadBrandContextAsync(modelParent.BrandID);
                return View(viewModel);
            }
            return RedirectToAction("Index", "Brand");
        }

        [HttpGet]
        public async Task<IActionResult> Create(int modelId)
        {
            Model? modelParent = await GetModelAsync(modelId);
            if (modelParent is not null)
            {
                await LoadBrandContextAsync(modelParent.BrandID);
                return View("CreateEdit", new SettingViewModel() { ParentId = modelParent.ModelID, ParentName = modelParent.ModelName, FormAction = FormAction.Create });
            }
            return RedirectToAction("Index", "Brand");

        }

        [HttpPost]
        public async Task<IActionResult> Create(SettingViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    Trim createdTrim = await _trimService.CreateAsync(MapToSettingViewModel(viewModel));
                    TempData["Success"] = $"La finition '{createdTrim.TrimName}' a été créée avec succès";
                    return RedirectToAction("Index", new { modelID = createdTrim.ModelID });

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
        public async Task<IActionResult> Edit(int trimID)
        {
            Trim? trim = await GetTrimAsync(trimID);
            if (trim is not null)
            {
                SettingViewModel viewModel = MapToSettingViewModel(trim);
                viewModel.FormAction = FormAction.Edit;
                Model? parentModel = await GetModelAsync(trim.ModelID);
                if(parentModel is not null)
                    await LoadBrandContextAsync(parentModel.BrandID);
                return View("CreateEdit", viewModel);
            }

            return RedirectToAction("Index", "Brand");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(SettingViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var updatedTrim = await _trimService.UpdateAsync(MapToSettingViewModel(viewModel));
                    TempData["Success"] = $"La finition '{updatedTrim.TrimName}' a été modifiée avec succès";
                    return RedirectToAction("Index", new { modelID = updatedTrim.ModelID });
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
        public async Task<IActionResult> Delete(int trimID)
        {
            Trim? trim = await GetTrimAsync(trimID);
            if (trim is not null)
            {
                SettingViewModel viewModel = MapToSettingViewModel(trim);
                Model? parentModel = await GetModelAsync(trim.ModelID);
                if (parentModel is not null)
                    await LoadBrandContextAsync(parentModel.BrandID);
                return View(viewModel);
            }
            return RedirectToAction("Index", "Brand");

        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int trimID)
        {
            bool? isDeleted = null;
            string trimName = string.Empty;
            int parentModelId;
            Trim? trim = await GetTrimAsync(trimID);
            if (trim is not null)
            {
                trimName = trim.TrimName;
                parentModelId = trim.ModelID;
                try
                {
                    isDeleted = await _trimService.DeleteAsync(trim);

                }
                catch (Exception ex)
                {
                    TempData["Error"] = ex.Message;

                }

                if (isDeleted is true)
                    TempData["Success"] = $"La finition '{trimName}' a été supprimée avec succès";
                else if (isDeleted is true)
                    TempData["Error"] = $"La finition'{trimName}' n'a pas pu être supprimée!";
                                
                return RedirectToAction("Index", new { modelID = parentModelId });

            }
            return RedirectToAction("Index", "Brand");


        }

        #region private methods
        private SettingViewModel MapToSettingViewModel(Trim trim)
        {
            return new SettingViewModel()
            {
                Id = trim.TrimID,
                Name = trim.TrimName,
                ParentId = trim.ModelID,
                ParentName = trim.Model?.ModelName
            };
        }

        private Trim MapToSettingViewModel(SettingViewModel viewModel)
        {
            return new Trim()
            {
                TrimID = viewModel.Id,
                TrimName = viewModel.Name,
                ModelID = viewModel.ParentId ?? 0
            };

        }

        private async Task<Model?> GetModelAsync(int modelId)
        {
            Model? model = await _modelService.GetByModelIDAsync(modelId);
            if (model is null)
            {
                TempData["Error"] = $"Le modèle d'identifiant {modelId} n'a pas été trouvé en base!";
            }
            return model;
        }

        private async Task<Trim?> GetTrimAsync(int trimId)
        {
            Trim? trim = await _trimService.GetByTrimIDAsync(trimId);
            if (trim is not null)
            {
                Model? model = await GetModelAsync(trim.ModelID);
                if (model is not null)
                    trim.Model = model;
            }
            else
            {
                TempData["Error"] = $"La finition d'identifiant {trimId} n'a pas été trouvée en base!";
            }
            return trim;
        }

        private async Task<Brand?> LoadBrandContextAsync(int brandId)
        {
            Brand? brand = await _brandService.GetByBrandIDAsync(brandId);
            if (brand is null)
            {
                TempData["Error"] = $"La marque d'identifiant {brandId} n'a pas été trouvée en base!";
            }
            ViewBag.BrandId = brand?.BrandID;
            ViewBag.BrandName = brand?.BrandName;
            return brand;
        }
        #endregion
    }
}
