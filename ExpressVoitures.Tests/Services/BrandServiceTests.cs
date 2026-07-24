using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Repositories;
using ExpressVoitures.Models.Services;
using Moq;

namespace ExpressVoitures.Tests.Services
{
    public class BrandServiceTests
    {
        #region Création
        [Fact]
        public async Task CreateAsync_ReturnBrand_WhenBrandNameDoesNotExist()
        {
            //Arrange            
            var brandToCreated = new Brand() { BrandName = "Renault" };

            var brands = new List<Brand>() {
                new() { BrandID = 1, BrandName = "Peugeot" },
                new() { BrandID = 2, BrandName = "Citroën" }
            };

            int initialBrandCount = brands.Count;

            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.AddAsync(It.IsAny<Brand>())).Callback((Brand b) => brands.Add(b));

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            unitOfWork.Setup(uow => uow.SaveChangesAsync()).ReturnsAsync(1);

            var service = new BrandService(unitOfWork.Object);

            //Act
            var newBrand = await service.CreateAsync(brandToCreated);

            //Assert
            Assert.NotNull(newBrand);
            Assert.IsType<Brand>(newBrand);
            Assert.Equal(brandToCreated.BrandName, newBrand.BrandName);
            Assert.Equal(brands.Count, initialBrandCount + 1);
            Assert.Contains(brands, b => b.BrandName == brandToCreated.BrandName);
            brandRepository.Verify(uow => uow.AddAsync(brandToCreated), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_ThrowException_WhenBrandNameAlreadyExists()
        {
            //Arrange            
            var brandToCreated = new Brand() { BrandName = "Renault" };

            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.ExistsByNameAsync(brandToCreated.BrandName)).ReturnsAsync(true);

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            unitOfWork.Setup(uow => uow.SaveChangesAsync()).ReturnsAsync(1);

            var service = new BrandService(unitOfWork.Object);
            Exception? exceptionBrandAlreadyExists = null;

            //Act
            try
            {
                await service.CreateAsync(brandToCreated);
            }
            catch (Exception ex)
            {
                exceptionBrandAlreadyExists = ex;
            }

            //Assert
            Assert.NotNull(exceptionBrandAlreadyExists);
            brandRepository.Verify(uow => uow.AddAsync(It.IsAny<Brand>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_ThrowException_WhenBrandIsNull()
        {
            //Arrange
            Brand? brandToCreate = null;
            var repository = new Mock<IBrandRepository>();

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(repository.Object);

            var service = new BrandService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.CreateAsync(brandToCreate!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.ExistsByNameAsync(It.IsAny<string>()), Times.Never);
            repository.Verify(repo => repo.AddAsync(It.IsAny<Brand>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }
        #endregion


        #region Modification        

        [Fact]
        public async Task UpdateAsync_ReturnBrand_WhenBrandExists()
        {
            //Arrange
            var existingBrand = new Brand() { BrandID = 1, BrandName = "Reno" };
            var updatedBrand = new Brand() { BrandID = existingBrand.BrandID, BrandName = "Renault" };

            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.GetByIDAsync(existingBrand.BrandID)).ReturnsAsync(existingBrand);            

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            unitOfWork.Setup(uow => uow.SaveChangesAsync()).ReturnsAsync(1);

            var brandService = new BrandService(unitOfWork.Object);

            //Act
            var result = await brandService.UpdateAsync(updatedBrand);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<Brand>(result);
            Assert.Equal(result.BrandID, updatedBrand.BrandID);
            Assert.Equal(result.BrandName, updatedBrand.BrandName);
            brandRepository.Verify(repo => repo.GetByIDAsync(existingBrand.BrandID), Times.Once);
            brandRepository.Verify(repo => repo.Update(existingBrand), Times.Once);            
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);

        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenBrandDoesNotExist()
        {
            //Arrange
            var brandToUpdate = new Brand() { BrandID = 5, BrandName = "Renault" };
            
            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.GetByIDAsync(It.IsAny<int>())).ReturnsAsync((Brand?)null);

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);            

            var service = new BrandService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(brandToUpdate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            brandRepository.Verify(repo => repo.GetByIDAsync(brandToUpdate.BrandID), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never); 

        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenBrandIsNull()
        {
            //Arrange
            Brand? brandToUpdate = null;
            var repository = new Mock<IBrandRepository>();

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(repository.Object);

            var service = new BrandService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(brandToUpdate!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.GetByIDAsync(It.IsAny<int>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        #endregion


        #region Suppression
        [Fact]
        public async Task DeleteAsync_ReturnTrue_WhenBrandExists()
        {
            //Arrange
            var initialBrands = new List<Brand>()
            {
                new(){BrandID=1, BrandName="Peugeot"},
                new(){BrandID=2, BrandName="Citroën"},
                new(){BrandID=3, BrandName="Renault"},
            };
            var brandToDelete = new Brand() { BrandID = 2, BrandName = "Citroën" };

            var repository = new Mock<IBrandRepository>();
            repository.Setup(repo => repo.GetByIDAsync(brandToDelete.BrandID)).ReturnsAsync(initialBrands[1]);
            repository.Setup(repo => repo.Remove(initialBrands[1])).Callback(() => initialBrands.Remove(initialBrands[1]));

            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByBrandIDAsync(brandToDelete.BrandID)).ReturnsAsync(new List<Model>());

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(repository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.SaveChangesAsync()).ReturnsAsync(1);

            var service = new BrandService(unitOfWork.Object);

            //Act
            bool result = await service.DeleteAsync(brandToDelete);            

            //Assert
            Assert.True(result);
            Assert.Equal(2, initialBrands.Count);
            repository.Verify(repo => repo.GetByIDAsync(brandToDelete.BrandID), Times.Once);
            repository.Verify(repo => repo.Remove(It.IsAny<Brand>()), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);
            Assert.DoesNotContain(initialBrands, b => b.BrandID == brandToDelete.BrandID);
            Assert.DoesNotContain(initialBrands, b => b.BrandName == brandToDelete.BrandName);

        }

        [Fact]
        public async Task DeleteAsync_ReturnFalse_WhenBrandDoesNotExist()
        {
            //Arrange
            var initialBrands = new List<Brand>()
            {
                new(){BrandID=1, BrandName="Peugeot"},
                new(){BrandID=2, BrandName="Citroën"},
                new(){BrandID=3, BrandName="Renault"},
            };
            var brandToDelete = new Brand() { BrandID = 5, BrandName = "InexistantBrand" };

            var repository = new Mock<IBrandRepository>();
            repository.Setup(repo => repo.GetByIDAsync(brandToDelete.BrandID)).ReturnsAsync((Brand?)null);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(repository.Object);

            var service = new BrandService(unitOfWork.Object);

            //Act
            bool result = await service.DeleteAsync(brandToDelete);

            //Assert
            Assert.False(result);
            Assert.Equal(3, initialBrands.Count);
            repository.Verify(repo => repo.GetByIDAsync(brandToDelete.BrandID), Times.Once);
            repository.Verify(repo => repo.Remove(It.IsAny<Brand>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task DeleteAsync_ThrowException_WhenBrandIsNull()
        {

            //Arrange
            Brand? brandToDelete = null;
            var repository = new Mock<IBrandRepository>();

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(repository.Object);

            var service = new BrandService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.DeleteAsync(brandToDelete!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.GetByIDAsync(It.IsAny<int>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task DeleteAsync_ThrowException_WhenModelExists()
        {
            //Arrange
            var initialBrands = new List<Brand>()
            {
                new(){BrandID=1, BrandName="Peugeot"},
                new(){BrandID=2, BrandName="Citroën"},
                new(){BrandID=3, BrandName="Renault"},
            };
            var brandToDelete = new Brand() { BrandID = 2, BrandName = "Citroën" };
            var model = new Model() { BrandID = brandToDelete.BrandID, ModelID = 1, ModelName = "C3" };                        

            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.GetByIDAsync(brandToDelete.BrandID)).ReturnsAsync(initialBrands[1]);
            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByBrandIDAsync(brandToDelete.BrandID)).ReturnsAsync(new List<Model>() {model});

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            var service = new BrandService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                var result = await service.DeleteAsync(brandToDelete!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;

            }

            //Assert
            Assert.NotNull(exceptionResult);
            brandRepository.Verify(repo => repo.Remove(It.IsAny<Brand>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }
        #endregion


    }
}
