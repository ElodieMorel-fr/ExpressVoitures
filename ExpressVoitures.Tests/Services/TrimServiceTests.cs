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

        #region Modification
        [Fact]
        public async Task UpdateAsync_ThrowException_WhenTrimIsNull()
        {
            //Arrange
            Trim? trimToUpdate = null;
            var repository = new Mock<ITrimRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(repository.Object);
            var service = new TrimService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(trimToUpdate!);

            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.Update(It.IsAny<Trim>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenTrimIDIsZero()
        {
            //Arrange
            Trim trimToUpdate = GetInitialTrims()[0];
            trimToUpdate.TrimID = 0;
            var repository = new Mock<ITrimRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(repository.Object);
            var service = new TrimService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(trimToUpdate);

            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.Update(It.IsAny<Trim>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenTrimDoesNotExist()
        {
            //Arrange            
            Trim trimToUpdate = new Trim()
            {
                TrimID = 100,
                TrimName = "InexistantTrim",
                ModelID = 1,
                Model = new Model()
                {
                    ModelID = 1,
                    ModelName = "208",
                    BrandID = 1,
                    Brand = new Brand() { BrandID = 1, BrandName = "Peugeot" }
                },
            };            
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(trimToUpdate.TrimID)).ReturnsAsync((Trim?)null);            
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);            
            var service = new TrimService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(trimToUpdate);

            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            trimRepository.Verify(repo => repo.GetByIDAsync(trimToUpdate.TrimID), Times.Once);
            trimRepository.Verify(repo => repo.Update(It.IsAny<Trim>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenNewTrimNameAlreadyExistsForModel()
        {
            //Arrange            
            Trim trimToUpdate = GetInitialTrims()[0];
            trimToUpdate.TrimName = "Allure";
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(trimToUpdate.TrimID)).ReturnsAsync(GetInitialTrims()[0]);
            trimRepository.Setup(repo => repo.ExistsByNameForModelAsync(trimToUpdate.TrimName, trimToUpdate.ModelID)).ReturnsAsync(true);
            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(trimToUpdate.ModelID)).ReturnsAsync(GetInitialTrims()[0].Model);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            var service = new TrimService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(trimToUpdate);

            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            trimRepository.Verify(repo => repo.GetByIDAsync(trimToUpdate.TrimID), Times.Once);
            trimRepository.Verify(repo => repo.Update(It.IsAny<Trim>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenModelIDIsZero()
        {
            //Arrange
            var initialTrims = GetInitialTrims();
            Trim trimToUpdate = initialTrims[0];
            trimToUpdate.ModelID = 0;
            var trimRepository = new Mock<ITrimRepository>();
            var modelRepository = new Mock<IModelRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            var service = new TrimService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(trimToUpdate);

            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            trimRepository.Verify(repo => repo.Update(It.IsAny<Trim>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenModelNameIsModified()
        {        
            //Arrange            
            Trim trimToUpdate = GetInitialTrims()[0];
            trimToUpdate.Model.ModelName = "OtherName";
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(trimToUpdate.TrimID)).ReturnsAsync(GetInitialTrims()[0]);            
            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(trimToUpdate.ModelID)).ReturnsAsync(GetInitialTrims()[0].Model);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            var service = new TrimService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(trimToUpdate);

            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            trimRepository.Verify(repo => repo.GetByIDAsync(trimToUpdate.TrimID), Times.Once);
            trimRepository.Verify(repo => repo.Update(It.IsAny<Trim>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenModelBrandIDIsModified()
        {
            //Arrange            
            Trim trimToUpdate = GetInitialTrims()[0];
            trimToUpdate.Model.BrandID = 2;
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(trimToUpdate.TrimID)).ReturnsAsync(GetInitialTrims()[0]);
            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(trimToUpdate.ModelID)).ReturnsAsync(GetInitialTrims()[0].Model);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            var service = new TrimService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(trimToUpdate);

            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            trimRepository.Verify(repo => repo.GetByIDAsync(trimToUpdate.TrimID), Times.Once);
            trimRepository.Verify(repo => repo.Update(It.IsAny<Trim>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_ThrowException_WhenModelBrandNameIsModified()
        {
            //Arrange            
            Trim trimToUpdate = GetInitialTrims()[0];
            trimToUpdate.Model.Brand.BrandName = "OtherBrandName";
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(trimToUpdate.TrimID)).ReturnsAsync(GetInitialTrims()[0]);
            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(trimToUpdate.ModelID)).ReturnsAsync(GetInitialTrims()[0].Model);
            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.GetByIDAsync(trimToUpdate.Model.BrandID)).ReturnsAsync(GetInitialTrims()[0].Model.Brand);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            var service = new TrimService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(trimToUpdate);

            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            trimRepository.Verify(repo => repo.GetByIDAsync(trimToUpdate.TrimID), Times.Once);
            trimRepository.Verify(repo => repo.Update(It.IsAny<Trim>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_ReturnTrim_WhenInputIsValid()
        {
            //Arrange            
            Trim trimToUpdate = GetInitialTrims()[0];
            trimToUpdate.TrimName = "EDITION";
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(trimToUpdate.TrimID)).ReturnsAsync(GetInitialTrims()[0]);
            trimRepository.Setup(repo => repo.ExistsByNameForModelAsync(trimToUpdate.TrimName, trimToUpdate.ModelID)).ReturnsAsync(false);
            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(trimToUpdate.ModelID)).ReturnsAsync(GetInitialTrims()[0].Model);
            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.GetByIDAsync(trimToUpdate.Model.BrandID)).ReturnsAsync(GetInitialTrims()[0].Model.Brand);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);
            var service = new TrimService(unitOfWork.Object);
            
            //Act
            var result = await service.UpdateAsync(trimToUpdate);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<Trim>(result);
            trimRepository.Verify(repo => repo.GetByIDAsync(trimToUpdate.TrimID), Times.Once);
            trimRepository.Verify(repo => repo.Update(It.IsAny<Trim>()), Times.Once);
            modelRepository.Verify(repo => repo.GetByIDAsync(trimToUpdate.ModelID), Times.Once);
            modelRepository.Verify(repo => repo.Update(It.IsAny<Model>()), Times.Never);
            brandRepository.Verify(repo => repo.GetByIDAsync(trimToUpdate.Model.BrandID), Times.Once);
            brandRepository.Verify(repo => repo.Update(It.IsAny<Brand>()), Times.Never);

            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);
        }

        #endregion

        #region Suppression
        [Fact]
        public async Task DeleteAsync_ThrowException_WhenTrimIsNull()
        {
            //Arrange
            Trim? trimToDelete = null;
            
            var trimRepository = new Mock<ITrimRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            
            var service = new TrimService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.DeleteAsync(trimToDelete!);
            }
            catch (Exception ex)
            {
                exceptionResult = ex;                
            }

            //Assert
            Assert.NotNull(exceptionResult);
            trimRepository.Verify(repo => repo.Remove(It.IsAny<Trim>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ThrowException_WhenTrimIDIsZero()
        {
            //Arrange
            Trim trimToDelete = GetInitialTrims()[0];
            trimToDelete.TrimID = 0;
            var repository = new Mock<ITrimRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(repository.Object);
            var service = new TrimService(unitOfWork.Object);
            Exception? exceptionResult = null;

            //Act
            try
            {
                await service.DeleteAsync(trimToDelete);

            }
            catch (Exception ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            repository.Verify(repo => repo.Remove(It.IsAny<Trim>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);

        }

        [Fact]
        public async Task DeleteAsync_ReturnFalse_WhenTrimIDDoesNotExist()
        {
            //Arrange
            Trim trimToDelete = new Trim() { TrimID=100, TrimName="Inexistant Trim"};

            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(trimToDelete.TrimID)).ReturnsAsync((Trim?)null);
            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);

            var service = new TrimService(unitOfWork.Object);           

            //Act
            var result = await service.DeleteAsync(trimToDelete);           

            //Assert
            Assert.False(result);
            trimRepository.Verify(repo => repo.Remove(It.IsAny<Trim>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ReturnTrueAndDeleteOnlyTrim_WhenInputIsValid()
        {
            //Arrange
            var initialTrims = GetInitialTrims();            
            Trim trimToDelete = initialTrims[0]; 
            
            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(trimToDelete.TrimID)).ReturnsAsync(trimToDelete);
            trimRepository.Setup(repo => repo.GetByModelIDAsync(trimToDelete.ModelID)).ReturnsAsync(new List<Trim>() { initialTrims[1], initialTrims[2]});
            var modelRepository = new Mock<IModelRepository>();
            var brandRepository = new Mock<IBrandRepository>();

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);

            var service = new TrimService(unitOfWork.Object);

            //Act
            var result = await service.DeleteAsync(trimToDelete);

            //Assert
            Assert.True(result);            
            trimRepository.Verify(repo => repo.GetByIDAsync(trimToDelete.TrimID), Times.Once);
            trimRepository.Verify(repo => repo.Remove(trimToDelete), Times.Once);
            modelRepository.Verify(repo => repo.Remove(It.IsAny<Model>()), Times.Never);
            brandRepository.Verify(repo => repo.Remove(It.IsAny<Brand>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ReturnTrueAndDeleteModel_WhenTrimIsLastForModel()
        {
            //Arrange                      
            Trim trimToDelete = GetInitialTrims()[5];

            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(trimToDelete.TrimID)).ReturnsAsync(trimToDelete);
            trimRepository.Setup(repo => repo.GetByModelIDAsync(trimToDelete.ModelID)).ReturnsAsync(new List<Trim>() { });            
            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(trimToDelete.ModelID)).ReturnsAsync(trimToDelete.Model);
            var brandRepository = new Mock<IBrandRepository>();            

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);

            var service = new TrimService(unitOfWork.Object);

            //Act
            var result = await service.DeleteAsync(trimToDelete);

            //Assert
            Assert.True(result);
            trimRepository.Verify(repo => repo.GetByIDAsync(trimToDelete.TrimID), Times.Once);
            trimRepository.Verify(repo => repo.GetByModelIDAsync(trimToDelete.ModelID), Times.Once);
            trimRepository.Verify(repo => repo.Remove(trimToDelete), Times.Once);
            modelRepository.Verify(repo => repo.Remove(trimToDelete.Model), Times.Once);
            brandRepository.Verify(repo => repo.Remove(It.IsAny<Brand>()), Times.Never);
            unitOfWork.Verify(uow => uow.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ReturnTrueAndDeleteModelAndBrand_WhenTrimIsLastForBoth()
        {
            //Arrange                      
            Trim trimToDelete = GetInitialTrims()[6];

            var trimRepository = new Mock<ITrimRepository>();
            trimRepository.Setup(repo => repo.GetByIDAsync(trimToDelete.TrimID)).ReturnsAsync(trimToDelete);
            trimRepository.Setup(repo => repo.GetByModelIDAsync(trimToDelete.ModelID)).ReturnsAsync(new List<Trim>() { });
            var modelRepository = new Mock<IModelRepository>();
            modelRepository.Setup(repo => repo.GetByIDAsync(trimToDelete.ModelID)).ReturnsAsync(trimToDelete.Model);
            modelRepository.Setup(repo => repo.GetByBrandIDAsync(trimToDelete.Model.BrandID)).ReturnsAsync(new List<Model>() { });
            var brandRepository = new Mock<IBrandRepository>();
            brandRepository.Setup(repo => repo.GetByIDAsync(trimToDelete.Model.BrandID)).ReturnsAsync(trimToDelete.Model.Brand);
            

            var unitOfWork = new Mock<IUnitOfWork>();
            unitOfWork.Setup(uow => uow.TrimRepository).Returns(trimRepository.Object);
            unitOfWork.Setup(uow => uow.ModelRepository).Returns(modelRepository.Object);
            unitOfWork.Setup(uow => uow.BrandRepository).Returns(brandRepository.Object);

            var service = new TrimService(unitOfWork.Object);

            //Act
            var result = await service.DeleteAsync(trimToDelete);

            //Assert
            Assert.True(result);
            trimRepository.Verify(repo => repo.GetByIDAsync(trimToDelete.TrimID), Times.Once);
            trimRepository.Verify(repo => repo.GetByModelIDAsync(trimToDelete.ModelID), Times.Once);
            trimRepository.Verify(repo => repo.Remove(trimToDelete), Times.Once);
            modelRepository.Verify(repo => repo.Remove(trimToDelete.Model), Times.Once);
            brandRepository.Verify(repo => repo.Remove(trimToDelete.Model.Brand), Times.Once);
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
