using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Services;
using ExpressVoitures.Models.ViewModels;
using ExpressVoitures.Models.ViewModels.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpressVoitures.Controllers
{
    [Authorize(Roles = "Administrateur")]
    public class ModelController : Controller
    {
        private readonly IModelService _modelService;
        private readonly IBrandService _brandService;
        public ModelController(IModelService modelService, IBrandService branService)
        {
            _modelService = modelService;
            _brandService = branService;
        }

        [HttpGet]
        public async Task<IActionResult> GETModelsByBrandID(int brandID)
        {
            IEnumerable<Model> models = await _modelService.GetByBrandIDAsync(brandID);            
            return Json(models);            
            
        }

        public async Task<IActionResult> Index(int brandID)
        {
            Brand? brandParent = await GetBrandAsync(brandID);
            if(brandParent is not null)            
            {
                IEnumerable<Model> models = await _modelService.GetByBrandIDAsync(brandID);
                var viewModel = new SettingListViewModel() { ParentID = brandParent.BrandID, ParentName = brandParent.BrandName};
                foreach (var model in models)
                {
                    viewModel.SettingItems.Add(new SettingListViewModel.SettingItem() { Id = model.ModelID, Name = model.ModelName });

                }
                return View(viewModel);
            }
            return RedirectToAction("Index", "Brand");
        }

        [HttpGet]
        public async Task<IActionResult> Create(int brandId)
        {
            Brand? brandParent = await GetBrandAsync(brandId);
            if (brandParent is not null)
            {
                var viewModel = new SettingViewModel() {ParentId=brandId, FormAction = FormAction.Create };
                viewModel.SetParent(brandParent.BrandID, brandParent.BrandName);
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
                    Model createdModel = await _modelService.CreateAsync(MapToSettingViewModel(viewModel));
                    TempData["Success"] = $"Le modèle '{createdModel.ModelName}' a été créé avec succès";
                    return RedirectToAction("Index", new { brandID  = createdModel.BrandID});
                    
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            viewModel.FormAction = FormAction.Create;
            Brand? parentBrand = await GetBrandAsync(viewModel.ParentId ?? 0);
            if (parentBrand is not null)
                viewModel.SetParent(parentBrand.BrandID, parentBrand.BrandName);

            return View("CreateEdit", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int modelID)
        {
            Model? model = await GetModelAsync(modelID);
            if (model is not null)
            {     
                SettingViewModel viewModel = MapToSettingViewModel(model);                   
                viewModel.FormAction = FormAction.Edit;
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
                    var updatedModel = await _modelService.UpdateAsync(MapToSettingViewModel(viewModel));
                    TempData["Success"] = $"Le model '{updatedModel.ModelName}' a été modifié avec succès";
                    return RedirectToAction("Index", new { brandID = updatedModel.BrandID });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            viewModel.FormAction = FormAction.Edit;
            Brand? parentBrand = await GetBrandAsync(viewModel.ParentId ?? 0);
            if (parentBrand is not null)
                viewModel.SetParent(parentBrand.BrandID, parentBrand.BrandName);

            return View("CreateEdit", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int modelID)
        {
            Model? model = await GetModelAsync(modelID);            
            if (model is not null)
            {                
                SettingViewModel viewModel = MapToSettingViewModel(model);                  
                return View(viewModel);                              
            }
            return RedirectToAction("Index", "Brand");

        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int modelID)
        {
            bool? isDeleted = null;
            string modelName;
            Model? model = await GetModelAsync(modelID);            
            if (model is not null)
            {
                modelName = model.ModelName;
                try
                {
                    isDeleted = await _modelService.DeleteAsync(model);
                    
                }
                catch (Exception ex)
                {
                    TempData["Error"] = ex.Message;
                    
                }

                if (isDeleted is true)
                    TempData["Success"] = $"Le modèle '{modelName}' a été supprimé avec succès";
                else if(isDeleted is true)
                    TempData["Error"] = $"Le modèle'{modelName}' n'a pas pu être supprimé!";

                return RedirectToAction("Index", new { brandID = model.BrandID });

            }
            return RedirectToAction("Index","Brand");


        }
        #region private methods
        private SettingViewModel MapToSettingViewModel(Model model)
        {
            var viewModel = new SettingViewModel() {Id = model.ModelID, Name = model.ModelName, ParentId = model.BrandID};
            viewModel.SetParent(model.BrandID, model.Brand.BrandName);
            return viewModel;
        }

        private Model MapToSettingViewModel(SettingViewModel viewModel)
        {
            return new Model()
            {
                ModelID = viewModel.Id,
                ModelName = viewModel.Name,
                BrandID = viewModel.ParentId??0
            };                        
            
        }

        private async Task<Brand?> GetBrandAsync(int brandId)
        {
            Brand? brand = await _brandService.GetByBrandIDAsync(brandId);
            if (brand is null)
            {
                TempData["Error"] = $"La marque d'identifiant {brandId} n'a pas été trouvée en base!";
            }
            return brand;
        }

        private async Task<Model?> GetModelAsync(int modelId)
        {
            Model? model = await _modelService.GetByModelIDAsync(modelId);
            if(model is not null)
            {
                Brand? brand = await GetBrandAsync(model.BrandID);
                if (brand is not null)                
                    model.Brand = brand;
            }
            else
            {
                TempData["Error"] = $"Le modèle d'identifiant {modelId} n'a pas été trouvé en base!";
            }
            return model;
        }

        #endregion
    }
}
