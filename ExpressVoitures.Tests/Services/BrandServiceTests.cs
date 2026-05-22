using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Repositories;
using ExpressVoitures.Models.Services;
using Moq;

namespace ExpressVoitures.Tests.Services
{
    public class BrandServiceTests
    {
        [Fact]
        public async Task CreateAsync_ReturnBrand_WhenBrandNameNoExists()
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
        public async Task CreateAsync_ReturnException_WhenBrandNameAlreadyExists()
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
    }
}
