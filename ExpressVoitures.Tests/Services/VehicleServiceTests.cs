using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Repositories;
using ExpressVoitures.Models.Services;
using Moq;

namespace ExpressVoitures.Tests.Services
{
    public class VehicleServiceTests
    {
        #region Création
        
        [Fact]
        public async Task AddAsync_ThrowException_WhenVehicleIsNull()
        {
            //Arrange
            Vehicle? vehicleToCreate = null;

            var repository = new Mock<IVehicleRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(repository.Object);
            var service = new VehicleService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.AddAsync(vehicleToCreate!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.AddAsync(It.IsAny<Vehicle>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task AddAsync_ThrowException_WhenVINCodeIsEmpty()
        {
            //Arrange
            Vehicle vehicleToCreate = GetInitialVehicles()[0];
            vehicleToCreate.VINCode = "";

            var repository = new Mock<IVehicleRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(repository.Object);
            var service = new VehicleService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.AddAsync(vehicleToCreate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.AddAsync(It.IsAny<Vehicle>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }
        

        [Fact]
        public async Task AddAsync_ThrowException_WhenVINCodeAlreadyExists()
        {
            //Arrange
            var vehicles = GetInitialVehicles();
            Vehicle vehicleToCreate = new Vehicle() { VINCode = vehicles[0].VINCode, Trim = GetNewTrim("Honda", "FRV", "LX", 4, 4, 4), TrimID = 4, Year = 2014 };

            var repository = new Mock<IVehicleRepository>();
            repository.Setup(repo => repo.GetByVINCodeAsync(vehicleToCreate.VINCode)).ReturnsAsync(vehicles[0]);            
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(repository.Object);
            var service = new VehicleService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.AddAsync(vehicleToCreate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.AddAsync(It.IsAny<Vehicle>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task AddAsync_ThrowException_WhenTrimDoesNotExist()
        {
            //Arrange
            var vehicles = GetInitialVehicles();
            Vehicle vehicleToCreate = new Vehicle() { VINCode = "VF66666875454", Trim = GetNewTrim("Honda", "FRV", "LX", 4, 4, 4), TrimID = 4, Year = 2014 };

            var vehicleRepository = new Mock<IVehicleRepository>();
            vehicleRepository.Setup(repo => repo.GetByVINCodeAsync(vehicleToCreate.VINCode)).ReturnsAsync((Vehicle?)null);
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(vehicleToCreate.TrimID)).ReturnsAsync((Trim?)null);
            
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(vehicleRepository.Object);
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            var service = new VehicleService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.AddAsync(vehicleToCreate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            vehicleRepository.Verify(repo => repo.AddAsync(It.IsAny<Vehicle>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task AddAsync_ReturnVehicle_WhenInPutIsCorrect()
        {
            //Arrange
            var vehicles = GetInitialVehicles();
            Vehicle vehicleToCreate = new Vehicle() { VINCode = "VF66666875454", Trim = GetNewTrim("Honda", "FRV", "LX", 4, 4, 4), TrimID = 4, Year = 2014 };

            var vehicleRepository = new Mock<IVehicleRepository>();
            vehicleRepository.Setup(repo => repo.GetByVINCodeAsync(vehicleToCreate.VINCode)).ReturnsAsync((Vehicle?)null);
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(vehicleToCreate.TrimID)).ReturnsAsync(vehicleToCreate.Trim);
            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(vehicleToCreate.Trim.ModelID)).ReturnsAsync(vehicleToCreate.Trim.Model);
            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.GetByIDAsync(vehicleToCreate.Trim.Model.BrandID)).ReturnsAsync(vehicleToCreate.Trim.Model.Brand);

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(vehicleRepository.Object);
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            
            var service = new VehicleService(unitOfWork.Object);            

            //Act
            var result = await service.AddAsync(vehicleToCreate);            

            //Assert
            Assert.NotNull(result);
            Assert.IsType<Vehicle>(result);
            vehicleRepository.Verify(repo => repo.AddAsync(It.IsAny<Vehicle>()), Times.Once);            
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);

        }

        #endregion

       
        private List<Vehicle> GetInitialVehicles()
        {
            return new List<Vehicle>()
            {
                new Vehicle() { VINCode = "VF123456789", Year=2019, Trim= GetNewTrim("Mazda", "Miata", "LE", 1, 1,1) },
                new Vehicle() { VINCode = "VF987654321", Year=2007, Trim= GetNewTrim("Jeep", "Liberty", "Sport", 2, 2,2) },
                new Vehicle() { VINCode = "VF222333", Year=2007, Trim= GetNewTrim("Renault", "Scénic", "TCe", 3, 3,3) }
            };

        }

        private Trim GetNewTrim(string brandName, string ModelName, string TrimName, int TrimID, int ModelID, int BrandID)
        {
            var newBrand = new Brand() { BrandID = BrandID, BrandName = brandName };
            var newModel = new Model() { ModelID = ModelID, ModelName = ModelName, BrandID = BrandID, Brand = newBrand };
            
            return new Trim() { TrimID = TrimID, TrimName = TrimName, ModelID = ModelID, Model = newModel };
        }

    }
}
