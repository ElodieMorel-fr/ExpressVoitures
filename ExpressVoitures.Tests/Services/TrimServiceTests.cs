using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Repositories;
using ExpressVoitures.Models.Services;
using Moq;

namespace ExpressVoitures.Tests.Services
{
    public class TrimServiceTests
    {
        #region Création
        
        [Fact]
        public async Task CreateAsync_ThrowException_WhenTrimIsNull()
        {
            //Arrange
            Trim? trimToCreate = null;

            var repository = new Mock<ITrimRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(repository.Object);
            var service = new TrimService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                var result = await service.CreateAsync(trimToCreate!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.AddAsync(It.IsAny<Trim>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }
                
        [Fact]        
        public async Task CreateAsync_ThrowException_WhenTrimNameAlreadyExistsForModel()
        {
            //Arrange
            var initialTrims = GetInitialTrims();
            var trimToCreate = new Trim() {TrimName= initialTrims[0].TrimName, Model= initialTrims[0].Model, ModelID = initialTrims[0].ModelID };

            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(trimToCreate.ModelID)).ReturnsAsync(initialTrims[0].Model);
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.ExistsByNameForModelAsync(trimToCreate.TrimName,trimToCreate.ModelID)).ReturnsAsync(true);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            var service = new TrimService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                var result = await service.CreateAsync(trimToCreate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert            
            Assert.NotNull(exceptionResult);
            trimRepository.Verify(repo => repo.ExistsByNameForModelAsync(trimToCreate.TrimName, trimToCreate.ModelID), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_ThrowException_WhenModelIsNull()
        {
            //Arrange
            Model? nullModel = null;
            var trimToCreate = new Trim() { TrimName = "Finition KO", Model = nullModel! };

            var repository = new Mock<ITrimRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(repo => repo.TrimRepository).Returns(repository.Object);

            Exception? exceptionResult = null;
            var service = new TrimService(unitOfWork.Object);

            //Act
            try
            {
                await service.CreateAsync(trimToCreate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;                
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.AddAsync(It.IsAny<Trim>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task CreateAsync_ThrowException_WhenBrandIsNull()
        {
            //Arrange
            Brand? nullBrand = null;
            Model nullModel = new Model() { ModelName = "Model with null brand", Brand = nullBrand! };
            var trimToCreate = new Trim() { TrimName = "Finition KO", Model = nullModel! };

            var repository = new Mock<ITrimRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(repo => repo.TrimRepository).Returns(repository.Object);

            Exception? exceptionResult = null;
            var service = new TrimService(unitOfWork.Object);

            //Act
            try
            {
                await service.CreateAsync(trimToCreate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.AddAsync(It.IsAny<Trim>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task CreateAsync_ReturnTrim_WhenInputIsValidWithNewModelAndNewBrand()
        {
            //Arrange
            var newBrand = new Brand() { BrandName = "Renault" };
            var newModel = new Model() { ModelName = "Twingo", Brand = newBrand };
            var trimToCreate = new Trim() { TrimName = "techno", Model = newModel };

            var brandRepository = new Mock<IBrandRepository>();            
            brandRepository.Setup(repo => repo.GetByNameAsync(newBrand.BrandName)).ReturnsAsync((Brand?)null);
            var modelRepository = new Mock<IModelRepository>();            
            modelRepository.Setup(repo => repo.GetByNameAsync(newModel.ModelName)).ReturnsAsync((List<Model>?)null);
            var trimRepository = new Mock<ITrimRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            
            var service = new TrimService(unitOfWork.Object);

            //Act
            var result = await service.CreateAsync(trimToCreate);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<Trim>(result);
            modelRepository.Verify(repo => repo.GetByNameAsync(trimToCreate.Model.ModelName), Times.Once);
            modelRepository.Verify(repo => repo.AddAsync(trimToCreate.Model), Times.Once);
            brandRepository.Verify(repo => repo.GetByNameAsync(trimToCreate.Model.Brand.BrandName), Times.Once);
            brandRepository.Verify(repo => repo.AddAsync(newBrand), Times.Once);            
            trimRepository.Verify(repo => repo.AddAsync(trimToCreate), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_ReturnTrim_WhenBrandNameAndModelNameAlreadyExist()
        {
            //Arrange
            var initialTrims = GetInitialTrims();
            var model208Peugot = initialTrims[0].Model;          
            var trimToCreate = new Trim() { TrimName = "EDITION", 
                                            Model = new() { ModelName = model208Peugot.ModelName,
                                                            Brand = new() { BrandName = model208Peugot.Brand.BrandName}
                                                          }
                                           };

            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.GetByIDAsync(model208Peugot.BrandID)).ReturnsAsync(model208Peugot.Brand);
            var modelRepository = new Mock<IModelRepository>();            
            modelRepository.Setup(repo => repo.GetByNameAsync(trimToCreate.Model.ModelName)).ReturnsAsync(new List<Model>() { initialTrims[0].Model, initialTrims[6].Model });
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.ExistsByNameForModelAsync(trimToCreate.TrimName, model208Peugot.ModelID)).ReturnsAsync(false);

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            var service = new TrimService(unitOfWork.Object);

            //Act
            var result = await service.CreateAsync(trimToCreate);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<Trim>(result);            
            brandRepository.Verify(repo => repo.AddAsync(It.IsAny<Brand>()), Times.Never);            
            modelRepository.Verify(repo => repo.AddAsync(It.IsAny<Model>()), Times.Never);
            trimRepository.Verify(repo => repo.ExistsByNameForModelAsync(trimToCreate.TrimName, model208Peugot.ModelID), Times.Once);
            trimRepository.Verify(repo => repo.AddAsync(trimToCreate), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);

        }

        [Fact]
        public async Task CreateAsync_ReturnTrim_WhenBrandIDAndModelIDAlreadyExist()
        {
            //Arrange
            var initialTrims = GetInitialTrims();
            var model208Peugot = initialTrims[0].Model;
            var trimToCreate = new Trim() { TrimName = "EDITION", Model = model208Peugot, ModelID=model208Peugot.ModelID };           

            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.GetByIDAsync(model208Peugot.BrandID)).ReturnsAsync(model208Peugot.Brand);
            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(model208Peugot.ModelID)).ReturnsAsync(model208Peugot);
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.ExistsByNameForModelAsync(trimToCreate.TrimName, trimToCreate.ModelID)).ReturnsAsync(false);

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            var service = new TrimService(unitOfWork.Object);

            //Act
            var result = await service.CreateAsync(trimToCreate);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<Trim>(result);
            brandRepository.Verify(repo => repo.AddAsync(It.IsAny<Brand>()), Times.Never);
            brandRepository.Verify(repo => repo.GetByIDAsync(model208Peugot.BrandID), Times.Once);
            modelRepository.Verify(repo => repo.AddAsync(It.IsAny<Model>()), Times.Never);
            modelRepository.Verify(repo => repo.GetByIDAsync(model208Peugot.ModelID), Times.Once);
            trimRepository.Verify(repo => repo.ExistsByNameForModelAsync(trimToCreate.TrimName, model208Peugot.ModelID), Times.Once);
            trimRepository.Verify(repo => repo.AddAsync(trimToCreate), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);
        }

        #endregion

        private List<Trim> GetInitialTrims()
        {
            var Peugeot = new Brand() { BrandID = 1, BrandName = "Peugeot" };
            var MarqueFictive = new Brand() { BrandID = 2, BrandName = "MarqueFictive" };

            var models = new List<Model>() {
                new() { ModelID = 1, ModelName = "208",BrandID = Peugeot.BrandID, Brand = Peugeot},
                new() { ModelID = 2, ModelName = "3008",BrandID = Peugeot.BrandID, Brand = Peugeot},
                new() { ModelID = 3, ModelName = "5008",BrandID = Peugeot.BrandID, Brand = Peugeot},
                new() { ModelID = 4, ModelName = "208",BrandID = MarqueFictive.BrandID, Brand = MarqueFictive}
            };

            var initialTrims = new List<Trim>()
            {
                new(){TrimID=1, TrimName="Style", ModelID = models[0].ModelID, Model = models[0]},
                new(){TrimID=2, TrimName="Allure", ModelID = models[0].ModelID, Model = models[0]},
                new(){TrimID=3, TrimName="GT", ModelID = models[0].ModelID, Model = models[0]},
                new(){TrimID=4, TrimName="Allure", ModelID = models[1].ModelID, Model = models[1]},
                new(){TrimID=5, TrimName="GT", ModelID = models[1].ModelID, Model = models[1]},
                new(){TrimID=6, TrimName="GT", ModelID = models[2].ModelID, Model = models[2]},
                new(){TrimID=7, TrimName="Style", ModelID = models[3].ModelID, Model = models[3]},
            };

            return initialTrims;

        }

    }
}
