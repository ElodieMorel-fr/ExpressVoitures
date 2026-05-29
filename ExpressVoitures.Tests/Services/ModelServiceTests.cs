using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Repositories;
using ExpressVoitures.Models.Services;
using Moq;

namespace ExpressVoitures.Tests.Services
{
    public class ModelServiceTests
    {
        #region Création
        [Fact]
        public async Task CreateAsync_ReturnModel_WhenModelNameAndBrandDoNotExist()
        {     
            //Arrange            
            var models = GetInitialModels();
            var modeltoCreate = new Model()
            {                
                ModelName = "Golf",
                Brand = new() {BrandName = "Volkswagen" }
            };

            int initialModelsCount = models.Count;

            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.GetByIDAsync(It.IsAny<int>())).ReturnsAsync((Brand?)null);
            brandRepository.Setup(repo => repo.GetByNameAsync(It.IsAny<string>())).ReturnsAsync((Brand?)null);

            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.AddAsync(It.IsAny<Model>())).Callback((Model m) => models.Add(m));

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.SaveChangesAsync()).ReturnsAsync(1);

            var service = new ModelService(unitOfWork.Object);

            //Act
            var modelAdded = await service.CreateAsync(modeltoCreate);

            //Assert
            Assert.NotNull(modelAdded);
            Assert.IsType<Model>(modelAdded);
            Assert.Equal(modeltoCreate.ModelName, modelAdded.ModelName);
            Assert.Equal(initialModelsCount + 1 , models.Count);
            Assert.Contains(models, m => m.ModelName == modeltoCreate.ModelName);
            brandRepository.Verify(repo => repo.GetByIDAsync(modeltoCreate.BrandID), Times.Once);
            brandRepository.Verify(repo => repo.GetByNameAsync(modeltoCreate.Brand.BrandName), Times.Once);
            brandRepository.Verify(repo => repo.AddAsync(modeltoCreate.Brand), Times.Once);
            modelRepository.Verify(repo => repo.ExistsByNameForBrandAsync(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            modelRepository.Verify(repo => repo.AddAsync(modeltoCreate), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_ReturnModel_WhenModelNameDoesNotExistAndBrandExists()
        {
            //Arrange            
            var models = GetInitialModels();
            var modeltoCreate = new Model()
            {
                ModelName = "Clio",
                Brand = new() { BrandName = "Renault" }
            };
            var renault = new Brand(){ BrandID = 3, BrandName = "Renault" };
            int initialModelsCount = models.Count;

            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.GetByIDAsync(It.IsAny<int>())).ReturnsAsync((Brand?)null);
            brandRepository.Setup(repo => repo.GetByNameAsync(modeltoCreate.Brand.BrandName)).ReturnsAsync((renault));

            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.AddAsync(It.IsAny<Model>())).Callback((Model m) => models.Add(m));

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.SaveChangesAsync()).ReturnsAsync(1);

            var service = new ModelService(unitOfWork.Object);

            //Act
            var modelAdded = await service.CreateAsync(modeltoCreate);

            //Assert
            Assert.NotNull(modelAdded);
            Assert.IsType<Model>(modelAdded);
            Assert.Equal(modeltoCreate.ModelName, modelAdded.ModelName);
            Assert.Equal(initialModelsCount + 1, models.Count);
            Assert.Contains(models, m => m.ModelName == modeltoCreate.ModelName);
            brandRepository.Verify(repo => repo.GetByIDAsync(It.IsAny<int>()), Times.Once);
            brandRepository.Verify(repo => repo.GetByNameAsync(modeltoCreate.Brand.BrandName), Times.Once);
            brandRepository.Verify(repo => repo.AddAsync(It.IsAny<Brand>()), Times.Never);
            modelRepository.Verify(repo => repo.ExistsByNameForBrandAsync(modelAdded.ModelName, It.IsAny<int>()), Times.Once);
            modelRepository.Verify(repo => repo.AddAsync(modeltoCreate), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);
        }

        [Fact]        
        public async Task CreateAsync_ThrowException_WhenModelNameAlreadyExistsForBrand()
        {
            //Arrange            
            var models = GetInitialModels();
            var modeltoCreate = new Model()
            {
                ModelName = "TWINGO",
                Brand = new() { BrandName = "Renault" }
            };
            var renault = new Brand() { BrandID = 3, BrandName = "Renault" };
            int initialModelsCount = models.Count;

            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.GetByIDAsync(It.IsAny<int>())).ReturnsAsync((Brand?)null);
            brandRepository.Setup(repo => repo.GetByNameAsync(modeltoCreate.Brand.BrandName)).ReturnsAsync((renault));

            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.ExistsByNameForBrandAsync(modeltoCreate.ModelName, renault.BrandID)).ReturnsAsync(true);            

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            

            var service = new ModelService(unitOfWork.Object);
            Exception? exceptionBrandAlreadyExists = null;

            //Act
            try
            {
                var modelAdded = await service.CreateAsync(modeltoCreate);
            }
            catch (Exception ex)
            {
                exceptionBrandAlreadyExists = ex;
            }
            

            //Assert
            Assert.NotNull(exceptionBrandAlreadyExists);          
            brandRepository.Verify(repo => repo.GetByIDAsync(It.IsAny<int>()), Times.Once);
            brandRepository.Verify(repo => repo.GetByNameAsync(modeltoCreate.Brand.BrandName), Times.Once);
            brandRepository.Verify(repo => repo.AddAsync(It.IsAny<Brand>()), Times.Never);
            modelRepository.Verify(repo => repo.ExistsByNameForBrandAsync(modeltoCreate.ModelName, It.IsAny<int>()), Times.Once);
            modelRepository.Verify(repo => repo.AddAsync(modeltoCreate), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }


        [Fact]
        public async Task CreateAsync_ThrowException_WhenModelIsNull()
        {
            //Arrange            
            Model? modeltoCreate = null;            

            var brandRepository = new Mock<IBrandRepository>();
            var modelRepository = new Mock<IModelRepository>();
            
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);


            var service = new ModelService(unitOfWork.Object);
            Exception? exceptionBrandAlreadyExists = null;

            //Act
            try
            {
                var modelAdded = await service.CreateAsync(modeltoCreate!);
            }
            catch (Exception ex)
            {
                exceptionBrandAlreadyExists = ex;
            }


            //Assert
            Assert.NotNull(exceptionBrandAlreadyExists);
            brandRepository.Verify(repo => repo.GetByIDAsync(It.IsAny<int>()), Times.Never);
            brandRepository.Verify(repo => repo.GetByNameAsync(It.IsAny<string>()), Times.Never);
            brandRepository.Verify(repo => repo.AddAsync(It.IsAny<Brand>()), Times.Never);
            modelRepository.Verify(repo => repo.ExistsByNameForBrandAsync(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            modelRepository.Verify(repo => repo.AddAsync(It.IsAny<Model>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }

       
        #endregion

        private List<Model> GetInitialModels()
        {
            var Peugeot = new Brand() { BrandID = 1, BrandName = "Peugeot" };
            var Citroen = new Brand() { BrandID = 2, BrandName = "Citroën" };
            var Renault = new Brand() { BrandID = 3, BrandName = "Renault" };
            
            var initialModels = new List<Model>() {
                new() { ModelID = 1, ModelName = "Twingo",BrandID = Renault.BrandID, Brand = Renault},
                new() { ModelID = 2, ModelName = "207",BrandID = Peugeot.BrandID, Brand = Peugeot},
                new() { ModelID = 3, ModelName = "C4",BrandID = Citroen.BrandID, Brand = Citroen}

            };

            return initialModels;

        }
    }
}
