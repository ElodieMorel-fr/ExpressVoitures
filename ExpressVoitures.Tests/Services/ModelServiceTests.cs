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
            Exception? exceptionResult = null;

            //Act
            try
            {
                var modelAdded = await service.CreateAsync(modeltoCreate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }
            

            //Assert
            Assert.NotNull(exceptionResult);          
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
            Exception? exceptionResult = null;

            //Act
            try
            {
                var modelAdded = await service.CreateAsync(modeltoCreate!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }


            //Assert
            Assert.NotNull(exceptionResult);
            brandRepository.Verify(repo => repo.GetByIDAsync(It.IsAny<int>()), Times.Never);
            brandRepository.Verify(repo => repo.GetByNameAsync(It.IsAny<string>()), Times.Never);
            brandRepository.Verify(repo => repo.AddAsync(It.IsAny<Brand>()), Times.Never);
            modelRepository.Verify(repo => repo.ExistsByNameForBrandAsync(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            modelRepository.Verify(repo => repo.AddAsync(It.IsAny<Model>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }


        #endregion


        #region Modification

        [Fact]
        public async Task UpdateAsync_ReturnModel_WhenModelExists()
        {
            //Arrange
            var models = GetInitialModels();            
            var modelToUpdate = new Model() { ModelID = 2, ModelName = "207", BrandID = 1};
            modelToUpdate.ModelName = "107";

            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(modelToUpdate.ModelID)).ReturnsAsync(models[1]);

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.SaveChangesAsync()).ReturnsAsync(1);

            var service = new ModelService(unitOfWork.Object);

            //Act
            var result = await service.UpdateAsync(modelToUpdate);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<Model>(result);
            Assert.Equal(modelToUpdate.ModelName, result.ModelName);
            Assert.Equal(modelToUpdate.BrandID, result.BrandID);
            modelRepository.Verify(repo => repo.Update(modelToUpdate), Times.Once);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(),Times.Once);
            
        }           

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenModelIsNull()
        {
            //Arrange
            Model? modelToUpdate = null;
            var modelRepository = new Mock<IModelRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);

            var service = new ModelService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                var result = await service.UpdateAsync(modelToUpdate!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            modelRepository.Verify(repo => repo.Update(It.IsAny<Model>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(),Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenModelDoesNotExist()
        {
            //Arrange
            var modelToUpdate = new Model() { ModelID = 25, ModelName = "Nouveau Modèle", BrandID = 1 };

            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(modelToUpdate.ModelID)).ReturnsAsync((Model?) null);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            var service = new ModelService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                var result = await service.UpdateAsync(modelToUpdate);
            }
            catch (Exception ex)
            {

                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            modelRepository.Verify(repo => repo.GetByIDAsync(modelToUpdate.ModelID), Times.Once);
            modelRepository.Verify(repo => repo.Update(It.IsAny<Model>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenNewModelNameAlreadyExistsForBrand()
        {
            //Arrange
            var models = GetInitialModels();
            var modelToUpdate = new Model() { ModelID = 2, ModelName = "207", BrandID = 1 };
            modelToUpdate.ModelName = "208";

            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.ExistsByNameForBrandAsync(modelToUpdate.ModelName, modelToUpdate.BrandID)).ReturnsAsync(true);
            modelRepository.Setup(repo => repo.GetByIDAsync(modelToUpdate.ModelID)).ReturnsAsync(models[1]);

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);

            var service = new ModelService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                var result = await service.UpdateAsync(modelToUpdate);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }


            //Assert
            Assert.NotNull(exceptionResult);
            modelRepository.Verify(repo => repo.ExistsByNameForBrandAsync(modelToUpdate.ModelName, modelToUpdate.BrandID), Times.Once);
            modelRepository.Verify(repo => repo.Update(modelToUpdate), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenNewBrandAlreadyHasModelWithSameName()
        {
            //Arrange
            var models = GetInitialModels();
            var modelToUpdate = new Model() { ModelID = models[4].ModelID, ModelName = models[4].ModelName, BrandID = models[4].BrandID, Brand = new Brand() { BrandID = models[4].BrandID, BrandName = models[4].Brand.BrandName } };
            //Je modifie la marque du model : Ford vers Mitsubishi alors que ce même modèle existe déjà pour Mitsubishi
            modelToUpdate.BrandID = models[5].BrandID;
            modelToUpdate.Brand = new Brand() { BrandID = models[5].BrandID, BrandName = models[5].Brand.BrandName};
            
            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(modelToUpdate.ModelID)).ReturnsAsync(models[4]);
            modelRepository.Setup(repo => repo.ExistsByNameForBrandAsync(modelToUpdate.ModelName, modelToUpdate.BrandID)).ReturnsAsync(true);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            
            var service = new ModelService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                var result = await service.UpdateAsync(modelToUpdate);
            }
            catch (Exception ex)
            {

                exceptionResult = ex;
            }
            

            //Assert
            Assert.NotNull(exceptionResult);
            modelRepository.Verify(repo => repo.GetByIDAsync(models[4].ModelID), Times.Once);
            modelRepository.Verify(repo => repo.ExistsByNameForBrandAsync(models[4].ModelName, models[5].BrandID), Times.Once);
        }

        #endregion


        #region Suppression
        [Fact]
        public async Task DeleteAsync_ThrowException_WhenModelIsNull()
        {
            //Arrange
            Model? modelToDelete = null;
            var modelRepository = new Mock<IModelRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            var service = new ModelService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                var result = await service.DeleteAsync(modelToDelete!);

            }
            catch (Exception ex)
            {
                exceptionResult = ex;                
            }

            //Assert
            Assert.NotNull(exceptionResult);
            modelRepository.Verify(repo => repo.Remove(It.IsAny<Model>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ReturnFalse_WhenModelDoesNotExist()
        {
            //Arrange
            Model? modelToDelete = new Model() { ModelID = 1000, ModelName = "Inexistant Model", BrandID = 1 };

            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(modelToDelete.ModelID)).ReturnsAsync((Model?)null);

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);

            var service = new ModelService(unitOfWork.Object);

            //Act
            var result = await service.DeleteAsync(modelToDelete!);

            //Assert
            Assert.False(result);
            modelRepository.Verify(repo => repo.Remove(modelToDelete), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ThrowException_WhenTrimExists()
        {
            //Arrange
            var models = GetInitialModels();
            var modelToDelete = new Model() { ModelID = models[1].ModelID, ModelName = models[1].ModelName, BrandID = models[1].BrandID, Brand = models[1].Brand };
            List<Trim> linkedTrims = new List<Trim>();
            linkedTrims.Add(new Trim() { TrimID = 1, TrimName = "Sport" });

            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(modelToDelete.ModelID)).ReturnsAsync(models[1]);
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByModelIDAsync(modelToDelete.ModelID)).ReturnsAsync(linkedTrims);

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);            
            var service = new ModelService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {                
                var result = await service.DeleteAsync(modelToDelete!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;
                
            }

            //Assert
            Assert.NotNull(exceptionResult);
            modelRepository.Verify(repo => repo.Remove(It.IsAny<Model>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ReturnTrue_WhenModelHasNoTrim()
        {
            //Arrange
            var models = GetInitialModels();
            var modelToDelete = new Model() { ModelID = models[0].ModelID, ModelName = models[0].ModelName, BrandID = models[0].BrandID, Brand = models[0].Brand };                       
            
            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(modelToDelete.ModelID)).ReturnsAsync(models[0]);            
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByModelIDAsync(modelToDelete.ModelID)).ReturnsAsync(new List<Trim>());

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.SaveChangesAsync()).ReturnsAsync(1);
            
            var service = new ModelService(unitOfWork.Object);

            //Act
            var result = await service.DeleteAsync(modelToDelete!);

            //Assert
            Assert.True(result);
            modelRepository.Verify(repo => repo.GetByIDAsync(modelToDelete.ModelID), Times.Once);
            trimRepository.Verify(repo => repo.GetByModelIDAsync(modelToDelete.ModelID), Times.Once);            
            modelRepository.Verify(repo => repo.Remove(modelToDelete), Times.Once);            
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);
        }

        #endregion


        private List<Model> GetInitialModels()
        {
            var Peugeot = new Brand() { BrandID = 1, BrandName = "Peugeot" };
            var Citroen = new Brand() { BrandID = 2, BrandName = "Citroën" };
            var Renault = new Brand() { BrandID = 3, BrandName = "Renault" };
            var Ford = new Brand() { BrandID = 4, BrandName = "Ford" };
            var Mitsubishi = new Brand() { BrandID = 5, BrandName = "Mitsubishi" };

            var initialModels = new List<Model>() {
                new() { ModelID = 1, ModelName = "Twingo",BrandID = Renault.BrandID, Brand = Renault},
                new() { ModelID = 2, ModelName = "207",BrandID = Peugeot.BrandID, Brand = Peugeot},
                new() { ModelID = 3, ModelName = "C4",BrandID = Citroen.BrandID, Brand = Citroen},
                new() { ModelID = 4, ModelName = "208",BrandID = Peugeot.BrandID, Brand = Peugeot},
                new() { ModelID = 5, ModelName = "Mustang",BrandID = Ford.BrandID, Brand = Ford},
                new() { ModelID = 6, ModelName = "Mustang",BrandID = Mitsubishi.BrandID, Brand = Mitsubishi}
            };

            return initialModels;

        }
    }
}
