using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Repositories;
using ExpressVoitures.Models.Services;
using Microsoft.AspNetCore.Hosting;
using Moq;

namespace ExpressVoitures.Tests.Services
{
    public class ListingServiceTests
    {
        #region Création
        [Fact]
        public async Task CreateAsync_ThrowException_WhenListingIsNull()
        {
            //Arrange
            Listing? listingToCreate = null;

            var repository = new Mock<IListingRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();            
            unitOfWork.Setup(uow => uow.ListingRepository).Returns(repository.Object);
            var webHostEnvironment = new Mock<IWebHostEnvironment>();
            var service = new ListingService(unitOfWork.Object, webHostEnvironment.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.CreateAsync(listingToCreate!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.AddAsync(It.IsAny<Listing>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task CreateAsync_ThrowException_WhenVehicleFileIsMissing()
        {
            //Arrange
            Listing listingToCreate = new Listing();
            var repository = new Mock<IListingRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();            
            unitOfWork.Setup(uow => uow.ListingRepository).Returns(repository.Object);
            var webHostEnvironment = new Mock<IWebHostEnvironment>();
            var service = new ListingService(unitOfWork.Object, webHostEnvironment.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.CreateAsync(listingToCreate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.AddAsync(It.IsAny<Listing>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task CreateAsync_ThrowException_WhenVehicleFileDoesNotExist()
        {
            //Arrange
            Listing listingToCreate = new Listing() { VehicleFileID = 1 };
            var vehicleFile = new VehicleFile()
            {
                VehicleFileID = 1,
                PurchaseDate = new DateOnly(2026, 2, 18),
                RepairDetails = "Changement boite de vitesse",
                RepairCost = 600,
                VINCode = "VF123457987"
            };
            
            var listingRepository = new Mock<IListingRepository>();
            var vehicleFileRepository = new Mock<IVehicleFileRepository>();
            vehicleFileRepository.Setup(repo => repo.GetByIDAsync(listingToCreate.VehicleFileID)).ReturnsAsync((VehicleFile?)null);            
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ListingRepository).Returns(listingRepository.Object);
            unitOfWork.Setup(uow => uow.VehicleFileRepository).Returns(vehicleFileRepository.Object);
            
            var webHostEnvironment = new Mock<IWebHostEnvironment>();
            var service = new ListingService(unitOfWork.Object, webHostEnvironment.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.CreateAsync(listingToCreate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            listingRepository.Verify(repo => repo.AddAsync(It.IsAny<Listing>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task CreateAsync_ReturnListing_WhenInputIsCorrect()
        {
            //Arrange
            Listing listingToCreate = new Listing() { VehicleFileID = 1};
            var vehicleFile = new VehicleFile()
            {
                VehicleFileID = 1,
                PurchaseDate = new DateOnly(2026, 2, 18),
                RepairDetails = "Changement boite de vitesse",
                RepairCost = 600,
                VINCode="VF123457987"
            };
            var listingRepository = new Mock<IListingRepository>();
            var vehicleFileRepository = new Mock<IVehicleFileRepository>();
            vehicleFileRepository.Setup(repo => repo.GetByIDAsync(listingToCreate.VehicleFileID)).ReturnsAsync(vehicleFile);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ListingRepository).Returns(listingRepository.Object);
            unitOfWork.Setup(uow => uow.VehicleFileRepository).Returns(vehicleFileRepository.Object);
            var webHostEnvironment = new Mock<IWebHostEnvironment>();
            var service = new ListingService(unitOfWork.Object, webHostEnvironment.Object);            

            //Act
            var result =  await service.CreateAsync(listingToCreate);
            
            //Assert
            Assert.NotNull(result);
            Assert.IsType<Listing>(result);
            listingRepository.Verify(repo => repo.AddAsync(listingToCreate), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);

        }

        #endregion

        #region Modification
        [Fact]
        public async Task UpdateAsync_ThrowException_WhenListingIsNull()
        {
            //Arrange
            Listing? listingToUpdate = null;

            var repository = new Mock<IListingRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ListingRepository).Returns(repository.Object);
            var webHostEnvironment = new Mock<IWebHostEnvironment>();
            var service = new ListingService(unitOfWork.Object, webHostEnvironment.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(listingToUpdate!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.Update(It.IsAny<Listing>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }       

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenVehicleFileIDIsZero()
        {
            //Arrange
            Listing listingToUpdate = new Listing();
            var repository = new Mock<IListingRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ListingRepository).Returns(repository.Object);
            var webHostEnvironment = new Mock<IWebHostEnvironment>();
            var service = new ListingService(unitOfWork.Object, webHostEnvironment.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(listingToUpdate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.Update(It.IsAny<Listing>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenListingDoesNotExist()
        {
            //Arrange
            Listing listingToUpdate = new Listing() { VehicleFileID = 1};

            var repository = new Mock<IListingRepository>();
            repository.Setup(repo => repo.GetByIDAsync(It.IsAny<int>())).ReturnsAsync((Listing?)null);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ListingRepository).Returns(repository.Object);
            var webHostEnvironment = new Mock<IWebHostEnvironment>();
            var service = new ListingService(unitOfWork.Object, webHostEnvironment.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(listingToUpdate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.Update(It.IsAny<Listing>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task UpdateAsync_ReturnListing_WhenInputIsCorrect()
        {
            //Arrange
            Listing listingInDataBase = new Listing() { VehicleFileID = 1, Description ="A renseigner" };
            var vehicleFile = new VehicleFile()
            {
                VehicleFileID = 1,
                PurchaseDate = new DateOnly(2026, 2, 18),
                RepairDetails = "Changement boite de vitesse",
                RepairCost = 600,
                VINCode = "VF123457987"
            };            
            Listing listingToUpdate = new Listing() 
            { 
                VehicleFileID = 1, 
                Description = "A vendre, FRV Honda noire de 2011 avec nouvelle boite automatique" 
            };

            var listingRepository = new Mock<IListingRepository>();
            listingRepository.Setup(repo => repo.GetByIDAsync(listingToUpdate.VehicleFileID)).ReturnsAsync(listingInDataBase);            
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ListingRepository).Returns(listingRepository.Object);
            var webHostEnvironment = new Mock<IWebHostEnvironment>();
            var service = new ListingService(unitOfWork.Object, webHostEnvironment.Object);

            //Act
            var result = await service.UpdateAsync(listingToUpdate);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<Listing>(result);
            listingRepository.Verify(repo => repo.Update(listingInDataBase), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);

        }

        #endregion

        #region Suppression
        [Fact]
        public async Task DeleteAsync_ThrowException_WhenListingIsNull()
        {
            //Arrange
            Listing? listingToDelete = null;

            var repository = new Mock<IListingRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ListingRepository).Returns(repository.Object);
            var webHostEnvironment = new Mock<IWebHostEnvironment>();            
            var service = new ListingService(unitOfWork.Object, webHostEnvironment.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.DeleteAsync(listingToDelete!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.Remove(It.IsAny<Listing>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task DeleteAsync_ThrowException_WhenVehicleFileIDIsZero()
        {
            //Arrange
            Listing listingToDelete = new Listing();
            var repository = new Mock<IListingRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ListingRepository).Returns(repository.Object);
            var webHostEnvironment = new Mock<IWebHostEnvironment>();
            var service = new ListingService(unitOfWork.Object, webHostEnvironment.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.DeleteAsync(listingToDelete);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.Remove(It.IsAny<Listing>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task DeleteAsync_ReturnFalse_WhenListingDoesNotExist()
        {
            //Arrange
            Listing listingToDelete = new Listing() { VehicleFileID = 1 };

            var repository = new Mock<IListingRepository>();
            repository.Setup(repo => repo.GetByIDAsync(It.IsAny<int>())).ReturnsAsync((Listing?)null);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ListingRepository).Returns(repository.Object);
            var webHostEnvironment = new Mock<IWebHostEnvironment>();
            var service = new ListingService(unitOfWork.Object, webHostEnvironment.Object);            

            //Act
            var result = await service.DeleteAsync(listingToDelete);            

            //Assert
            Assert.False(result);
            repository.Verify(repo => repo.Remove(It.IsAny<Listing>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task DeleteAsync_ReturnTrue_WhenInputIsCorrect()
        {
            //Arrange
            Listing listingInDataBase = new Listing() { VehicleFileID = 1, Description = "A vendre, FRV Honda noire de 2011 avec nouvelle boite automatique" };
            var vehicleFile = new VehicleFile()
            {
                VehicleFileID = 1,
                PurchaseDate = new DateOnly(2026, 2, 18),
                RepairDetails = "Changement boite de vitesse",
                RepairCost = 600,
                VINCode = "VF123457987"
            };
            Listing listingToDelete = new Listing()
            {
                VehicleFileID = 1                
            };

            var listingRepository = new Mock<IListingRepository>();
            listingRepository.Setup(repo => repo.GetByIDAsync(listingToDelete.VehicleFileID)).ReturnsAsync(listingInDataBase);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ListingRepository).Returns(listingRepository.Object);
            var webHostEnvironment = new Mock<IWebHostEnvironment>();
            var service = new ListingService(unitOfWork.Object, webHostEnvironment.Object);

            //Act
            var result = await service.DeleteAsync(listingToDelete);

            //Assert
            Assert.True(result);            
            listingRepository.Verify(repo => repo.Remove(listingInDataBase), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);

        }

        #endregion

    }
}
