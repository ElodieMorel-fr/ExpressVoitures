using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpressVoitures.Controllers
{
    public class ModelController : Controller
    {
        private readonly IModelService _modelService;
        public ModelController(IModelService modelService)
        {
            _modelService = modelService;
        }

        [HttpGet]
        public async Task<IActionResult> GETModelsByBrandID(int brandID)
        {
            IEnumerable<Model> models = await _modelService.GetByBrandIDAsync(brandID);            
            return Json(models);            
            
        }
    }
}
