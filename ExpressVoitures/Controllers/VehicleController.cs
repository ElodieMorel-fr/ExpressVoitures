using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpressVoitures.Controllers
{
    public class VehicleController : Controller
    {
        private readonly IVehicleService _vehicleService;

        public VehicleController(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;
                
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<Vehicle> vehicles = await _vehicleService.GetAllVehiclesInInventoryAsync();

            return Ok(vehicles);
        }
    }
}
