using ExpressVoitures.Models.Entities;

namespace ExpressVoitures.Models.Services
{
    public interface IVehicleService
    {
        Task<Vehicle> AddAsync(Vehicle vehicle);
    }
}
