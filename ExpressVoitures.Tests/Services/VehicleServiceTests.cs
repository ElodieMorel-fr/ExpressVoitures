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
        public async Task CreateAsync_ThrowException_WhenVehicleIsNull()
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
                await service.CreateAsync(vehicleToCreate!);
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
        public async Task CreateAsync_ThrowException_WhenVINCodeIsEmpty()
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
                await service.CreateAsync(vehicleToCreate);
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
        public async Task CreateAsync_ThrowException_WhenVINCodeAlreadyExists()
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
                await service.CreateAsync(vehicleToCreate);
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
        public async Task CreateAsync_ThrowException_WhenTrimDoesNotExist()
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
                await service.CreateAsync(vehicleToCreate);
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
        public async Task CreateAsync_ReturnVehicle_WhenInPutIsCorrect()
        {
            //Arrange            
            Vehicle vehicleToCreate = new Vehicle() 
            { VINCode = "VF66666875454", 
              Trim = GetNewTrim("Honda", "FRV", "LX", 4, 4, 4), 
              TrimID = 4, 
              Year = 2014, 
              VehicleFile = new VehicleFile { PurchaseDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day)}
            };

            var vehicleRepository = new Mock<IVehicleRepository>();
            vehicleRepository.Setup(repo => repo.GetByVINCodeAsync(vehicleToCreate.VINCode)).ReturnsAsync((Vehicle?)null);
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(vehicleToCreate.TrimID)).ReturnsAsync(vehicleToCreate.Trim);
            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(vehicleToCreate.Trim.ModelID)).ReturnsAsync(vehicleToCreate.Trim.Model);
            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.GetByIDAsync(vehicleToCreate.Trim.Model.BrandID)).ReturnsAsync(vehicleToCreate.Trim.Model.Brand);
            var vehicleFileRepository = new Mock<IVehicleFileRepository>();

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(vehicleRepository.Object);
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            unitOfWork.Setup(uow => uow.VehicleFileRepository).Returns(vehicleFileRepository.Object);

            var service = new VehicleService(unitOfWork.Object);

            //Act
            var result = await service.CreateAsync(vehicleToCreate);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<Vehicle>(result);
            vehicleRepository.Verify(repo => repo.AddAsync(vehicleToCreate), Times.Once);
            vehicleFileRepository.Verify(repo => repo.AddAsync(vehicleToCreate.VehicleFile), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);

        }

        #endregion

        #region Modification
        [Fact]
        public async Task UpdateAsync_ThrowException_WhenVehicleIsNull()
        {
            //Arrange
            Vehicle? vehicleToUpdate = null;

            var repository = new Mock<IVehicleRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(repository.Object);
            var service = new VehicleService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(vehicleToUpdate!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.Update(It.IsAny<Vehicle>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenVINCodeIsEmpty()
        {
            //Arrange
            Vehicle vehicleToUpdate = GetInitialVehicles()[0];
            vehicleToUpdate.VINCode = "";

            var repository = new Mock<IVehicleRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(repository.Object);
            var service = new VehicleService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(vehicleToUpdate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.Update(It.IsAny<Vehicle>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenVehicleDoesNotExist()
        {
            //Arrange
            Vehicle vehicleToUpdate = new Vehicle() { VINCode = "VF66666875454", Trim = GetNewTrim("Honda", "FRV", "LX", 4, 4, 4), TrimID = 4, Year = 2014 };

            var repository = new Mock<IVehicleRepository>();
            repository.Setup(repo => repo.GetByVINCodeAsync(vehicleToUpdate.VINCode)).ReturnsAsync((Vehicle?)null);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(repository.Object);
            var service = new VehicleService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(vehicleToUpdate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.Update(It.IsAny<Vehicle>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenTrimIDIsZero()
        {
            //Arrange            
            Vehicle vehicleToUpdate = GetInitialVehicles()[0];
            vehicleToUpdate.TrimID = 0;


            var vehicleRepository = new Mock<IVehicleRepository>();
            vehicleRepository.Setup(repo => repo.GetByVINCodeAsync(vehicleToUpdate.VINCode)).ReturnsAsync(vehicleToUpdate);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(vehicleRepository.Object);

            var service = new VehicleService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(vehicleToUpdate);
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
        public async Task UpdateAsync_ThrowException_WhenTrimDoesNotExist()
        {
            //Arrange
            var initialVehicles = GetInitialVehicles();
            Vehicle vehicleToUpdate = GetInitialVehicles()[0];
            vehicleToUpdate.TrimID = initialVehicles[1].Trim.TrimID;
            vehicleToUpdate.Trim = initialVehicles[1].Trim;

            var vehicleRepository = new Mock<IVehicleRepository>();
            vehicleRepository.Setup(repo => repo.GetByVINCodeAsync(vehicleToUpdate.VINCode)).ReturnsAsync(initialVehicles[0]);
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(vehicleToUpdate.TrimID)).ReturnsAsync((Trim?)null);

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(vehicleRepository.Object);
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            var service = new VehicleService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(vehicleToUpdate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            //Dans ce TU: l'identifiant de finition du véhicule doit être différente de celle stockée en base!
            Assert.NotEqual(initialVehicles[0].TrimID, vehicleToUpdate.TrimID);
            vehicleRepository.Verify(repo => repo.Update(It.IsAny<Vehicle>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task UpdateAsync_ReturnVehicle_WhenInputIsCorrect()
        {
            //Arrange
            var initialVehicles = GetInitialVehicles();
            Vehicle vehicleToUpdate = GetInitialVehicles()[0];
            int old_TrimID = vehicleToUpdate.TrimID;
            vehicleToUpdate.TrimID = initialVehicles[1].Trim.TrimID;
            vehicleToUpdate.Trim = initialVehicles[1].Trim;
            vehicleToUpdate.Year = 1978;

            var vehicleRepository = new Mock<IVehicleRepository>();
            vehicleRepository.Setup(repo => repo.GetByVINCodeAsync(vehicleToUpdate.VINCode)).ReturnsAsync(initialVehicles[0]);
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(vehicleToUpdate.TrimID)).ReturnsAsync(vehicleToUpdate.Trim);
            var vehicleFileRepository = new Mock<IVehicleFileRepository>();

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(vehicleRepository.Object);
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.VehicleFileRepository).Returns(vehicleFileRepository.Object);
            var service = new VehicleService(unitOfWork.Object);

            //Act
            var result = await service.UpdateAsync(vehicleToUpdate);

            //Assert
            Assert.NotNull(result);
            //Dans ce TU: l'identifiant de finition du véhicule doit être différente de celle stockée en base!
            Assert.NotEqual(old_TrimID, result.TrimID);
            vehicleRepository.Verify(repo => repo.Update(initialVehicles[0]), Times.Once);
            vehicleFileRepository.Verify(repo => repo.Update(initialVehicles[0].VehicleFile), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);

        }
        #endregion

        #region Suppression

        [Fact]
        public async Task DeleteAsync_ThrowException_WhenVehicleIsNull()
        {

            //Arrange
            Vehicle? vehicleToDelete = null;

            var repository = new Mock<IVehicleRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(repository.Object);
            var service = new VehicleService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.DeleteAsync(vehicleToDelete!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.Remove(It.IsAny<Vehicle>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task DeleteAsync_ThrowException_WhenVINCodeIsEmpty()
        {
            //Arrange
            Vehicle vehicleToDelete = GetInitialVehicles()[0];
            vehicleToDelete.VINCode = "";

            var repository = new Mock<IVehicleRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(repository.Object);
            var service = new VehicleService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.DeleteAsync(vehicleToDelete);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.Remove(It.IsAny<Vehicle>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task DeleteAsync_ReturnFalse_WhenVehicleDoesNotExist()
        {
            //Arrange
            Vehicle vehicleToDelete = new Vehicle() { VINCode = "VF66666875454", Trim = GetNewTrim("Honda", "FRV", "LX", 4, 4, 4), TrimID = 4, Year = 2014 };

            var repository = new Mock<IVehicleRepository>();
            repository.Setup(repo => repo.GetByVINCodeAsync(vehicleToDelete.VINCode)).ReturnsAsync((Vehicle?)null);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(repository.Object);
            var service = new VehicleService(unitOfWork.Object);

            //Act
            var result = await service.DeleteAsync(vehicleToDelete);

            //Assert
            Assert.False(result);
            repository.Verify(repo => repo.Remove(It.IsAny<Vehicle>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task DeleteAsync_ThrowException_WhenListingExists()
        {
            //Arrange            
            Vehicle vehicleToDelete = GetInitialVehicles()[0];            

            var vehicleRepository = new Mock<IVehicleRepository>();
            vehicleRepository.Setup(repo => repo.GetByVINCodeAsync(vehicleToDelete.VINCode)).ReturnsAsync(vehicleToDelete);
            var vehicleFileRepository = new Mock<IVehicleFileRepository>();
            var listingRepository = new Mock<IListingRepository>();
            listingRepository.Setup(repo => repo.GetByIDAsync(vehicleToDelete.VehicleFile.VehicleFileID)).ReturnsAsync(vehicleToDelete.VehicleFile.Listing);

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(vehicleRepository.Object);
            unitOfWork.Setup(uow => uow.VehicleFileRepository).Returns(vehicleFileRepository.Object);
            unitOfWork.Setup(uow => uow.ListingRepository).Returns(listingRepository.Object);
            var service = new VehicleService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                var result = await service.DeleteAsync(vehicleToDelete);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }


            //Assert
            Assert.NotNull(exceptionResult);
            listingRepository.Verify(repo => repo.Remove(It.IsAny<Listing>()), Times.Never);
            vehicleFileRepository.Verify(repo => repo.Remove(vehicleToDelete.VehicleFile), Times.Never);
            vehicleRepository.Verify(repo => repo.Remove(vehicleToDelete), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ReturnTrue_WhenInputIsCorrect()
        {
            //Arrange            
            Vehicle vehicleToDelete = GetInitialVehicles()[0];
            vehicleToDelete.VehicleFile.Listing = null;

            var vehicleRepository = new Mock<IVehicleRepository>();
            vehicleRepository.Setup(repo => repo.GetByVINCodeAsync(vehicleToDelete.VINCode)).ReturnsAsync(vehicleToDelete);
            var vehicleFileRepository = new Mock<IVehicleFileRepository>();            
            var listingRepository = new Mock<IListingRepository>();
            listingRepository.Setup(repo => repo.GetByIDAsync(vehicleToDelete.VehicleFile.VehicleFileID)).ReturnsAsync(vehicleToDelete.VehicleFile.Listing);

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.VehicleRepository).Returns(vehicleRepository.Object);
            unitOfWork.Setup(uow => uow.VehicleFileRepository).Returns(vehicleFileRepository.Object);
            unitOfWork.Setup(uow => uow.ListingRepository).Returns(listingRepository.Object);
            var service = new VehicleService(unitOfWork.Object);

            //Act
            var result = await service.DeleteAsync(vehicleToDelete);

            //Assert
            Assert.True(result);
            listingRepository.Verify(repo => repo.Remove(It.IsAny<Listing>()), Times.Never);
            vehicleFileRepository.Verify(repo => repo.Remove(vehicleToDelete.VehicleFile), Times.Once);
            vehicleRepository.Verify(repo => repo.Remove(vehicleToDelete), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);

        }

        #endregion


        private List<Vehicle> GetInitialVehicles()
        {
            var vehicle1 = new Vehicle() { VINCode = "VF123456789", Year = 2019, Trim = GetNewTrim("Mazda", "Miata", "LE", 1, 1, 1), TrimID = 1 };
            vehicle1.VehicleFile = GetNewVehicleFile(vehicle1, new DateOnly(2022, 1, 7), 1800, 1);
            
            var vehicle2 = new Vehicle() { VINCode = "VF987654321", Year = 2007, Trim = GetNewTrim("Jeep", "Liberty", "Sport", 2, 2, 2), TrimID = 2 };
            vehicle2.VehicleFile = GetNewVehicleFile(vehicle2, new DateOnly(2022, 4, 2), 4500, 2);

            var vehicle3 = new Vehicle() { VINCode = "VF222333", Year = 2007, Trim = GetNewTrim("Renault", "Scénic", "TCe", 3, 3, 3), TrimID = 3 };
            vehicle3.VehicleFile = GetNewVehicleFile(vehicle3, new DateOnly(2022,4, 4), 1800, 3);

            return new List<Vehicle>() { vehicle1, vehicle2, vehicle3 };
                

        }

        private Trim GetNewTrim(string brandName, string ModelName, string TrimName, int TrimID, int ModelID, int BrandID)
        {
            var newBrand = new Brand() { BrandID = BrandID, BrandName = brandName };
            var newModel = new Model() { ModelID = ModelID, ModelName = ModelName, BrandID = BrandID, Brand = newBrand };

            return new Trim() { TrimID = TrimID, TrimName = TrimName, ModelID = ModelID, Model = newModel };
        }

        private VehicleFile GetNewVehicleFile(Vehicle vehicle, DateOnly purchaseDate, decimal purchasePrice, int vehicleFileID)
        {

            return new VehicleFile()
            {
                VehicleFileID = vehicleFileID,
                VINCode = vehicle.VINCode,                
                PurchaseDate = purchaseDate,
                PurchasePrice = purchasePrice, 
                Listing = new Listing() { Description = $"{vehicle.ToString()}, datant de {vehicle.Year}", VehicleFileID = vehicleFileID}                

            };            
            
        }

    }
}
