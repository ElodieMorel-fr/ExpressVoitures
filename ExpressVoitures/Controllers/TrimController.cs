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
            Model? modelParent = await LoadModelWithBrandAsync(modelID);
            if (modelParent is not null)
            {
                Brand? brandParent = await LoadBrandAsync(modelParent.BrandID);
                var viewModel = new SettingListViewModel() { ParentID = modelParent.ModelID, ParentName = modelParent.ModelName, GrandParentID = brandParent?.BrandID, GrandParentName = brandParent?.BrandName };
                IEnumerable<Trim> trims = await _trimService.GetByModelIDAsync(modelID);
                foreach (var trim in trims)
                {
                    viewModel.SettingItems.Add(new SettingListViewModel.SettingItem() { Id = trim.TrimID, Name = trim.TrimName });
                }
                return View(viewModel);
            }
            return RedirectToAction("Index", "Brand");
        }

        [HttpGet]
        public async Task<IActionResult> Create(int modelId)
        {
            Model? modelParent = await LoadModelWithBrandAsync(modelId);
            if (modelParent is not null)
            {                
                var viewModel = MapToSettingViewModel(new Trim() { ModelID = modelId, Model = modelParent });
                viewModel.FormAction = FormAction.Create;
                viewModel.Parent = CreateParentsForSettingViewModel(modelParent);
                return View("CreateEdit", viewModel);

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
            var model = await LoadModelWithBrandAsync(viewModel.ParentId??0);
            if (model is not null)                          
                viewModel.Parent = CreateParentsForSettingViewModel(model);
                
            return View("CreateEdit", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int trimID)
        {
            Trim? trim = await LoadTrimWithModelAndBrandAsync(trimID);
            if (trim is not null)
            {
                SettingViewModel viewModel = MapToSettingViewModel(trim);
                viewModel.FormAction = FormAction.Edit;
                viewModel.Parent = CreateParentsForSettingViewModel(trim.Model);                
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
            var model = await LoadModelWithBrandAsync(viewModel.ParentId ?? 0);
            if (model is not null)
                viewModel.Parent = CreateParentsForSettingViewModel(model);
            return View("CreateEdit", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int trimID)
        {
            Trim? trim = await LoadTrimWithModelAndBrandAsync(trimID);
            if (trim is not null)
            {
                SettingViewModel viewModel = MapToSettingViewModel(trim);                
                return View(viewModel);
            }
            return RedirectToAction("Index", "Brand");

        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int trimID)
        {
            bool? isDeleted = null;
            string trimName;
            int parentModelId;
            Trim? trim = await LoadTrimWithModelAndBrandAsync(trimID);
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
            var viewModel = new SettingViewModel() { Id = trim.TrimID, Name = trim.TrimName, ParentId=trim.ModelID };
            viewModel.Parent = CreateParentsForSettingViewModel(trim.Model);            
            return viewModel;           
        }

        private SettingViewModel CreateParentsForSettingViewModel(Model modelWithBrand)
        {
            var parent = new SettingViewModel() { Id = modelWithBrand.ModelID, Name = modelWithBrand.ModelName, ParentId = modelWithBrand.BrandID };
            parent.SetParent(modelWithBrand.BrandID, modelWithBrand.Brand.BrandName);
            return parent;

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

        private async Task<Trim?> LoadTrimWithModelAndBrandAsync(int trimId)
        {
            Trim? trim = await _trimService.GetByTrimIDAsync(trimId);
            if (trim is not null)
            {
                Model? model = await LoadModelWithBrandAsync(trim.ModelID);
                if (model is not null)
                    trim.Model = model;
            }
            else
            {
                TempData["Error"] = $"La finition d'identifiant {trimId} n'a pas été trouvée en base!";
            }
            return trim;
        }

        private async Task<Model?> LoadModelWithBrandAsync(int modelId)
        {
            Model? model = await _modelService.GetByModelIDAsync(modelId);
            if (model is not null)
            {
                Brand? brand = await LoadBrandAsync(model.BrandID);
                if (brand is not null)
                    model.Brand = brand;
            }
            else
            {
                TempData["Error"] = $"Le modèle d'identifiant {modelId} n'a pas été trouvée en base!";
            }
            return model;
        }

        private async Task<Brand?> LoadBrandAsync(int brandId)
        {
            Brand? brand = await _brandService.GetByBrandIDAsync(brandId);
            if (brand is null)
            {
                TempData["Error"] = $"La marque d'identifiant {brandId} n'a pas été trouvée en base!";
            }            
            return brand;
        }
        #endregion
    }
}
