using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpressVoitures.Controllers
{
    public class TrimController : Controller
    {
        private readonly ITrimService _trimService;
        public TrimController(ITrimService trimService)
        {
            _trimService = trimService;
                 
        }
                

        [HttpGet]
        public async Task<IActionResult> GETTrimsByModelID(int modelID)
        {
            IEnumerable<Trim> trims = await _trimService.GetByModelIDAsync(modelID);
            return Json(trims);
            
        }
    }
}
