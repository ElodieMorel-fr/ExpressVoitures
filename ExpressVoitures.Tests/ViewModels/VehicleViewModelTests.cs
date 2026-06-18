using ExpressVoitures.Models.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace ExpressVoitures.Tests.ViewModels
{
    public class VehicleViewModelTests
    {
        [Fact]
        public async Task VehicleViewModel_ShouldBeInvalid_WhenVINCodeIsEmpty()
        {
            //Arrange
            VehicleViewModel vehicule = CreateValidVehicleViewModel();
            vehicule.VINCode = "";
            var validationContext = new ValidationContext(vehicule);
            var validationResults = new List<ValidationResult>();

            //Act
            bool isValid = Validator.TryValidateObject(vehicule, validationContext, validationResults, validateAllProperties: true);

            //Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains(validationResults, v => v.ErrorMessage == "Code VIN obligatoire");

        }

        [Fact]
        public async Task VehicleViewModel_ShouldBeInvalid_WhenVINCodeLengthIsNot17()
        {
            //Arrange
            VehicleViewModel vehicule = CreateValidVehicleViewModel();
            vehicule.VINCode = "VF212364";
            var validationContext = new ValidationContext(vehicule);
            var validationResults = new List<ValidationResult>();

            //Act
            bool isValid = Validator.TryValidateObject(vehicule, validationContext, validationResults, validateAllProperties: true);

            //Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains(validationResults, v => v.ErrorMessage == "Le code VIN doit contenir 17 caractères");

        }

        [Fact]
        public async Task VehicleViewModel_ShouldBeInvalid_WhenYearIsNull()
        {
            //Arrange
            VehicleViewModel vehicule = CreateValidVehicleViewModel();
            vehicule.Year = null;
            var validationContext = new ValidationContext(vehicule);
            var validationResults = new List<ValidationResult>();

            //Act
            bool isValid = Validator.TryValidateObject(vehicule, validationContext, validationResults, validateAllProperties: true);

            //Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains(validationResults, v => v.ErrorMessage == "Année obligatoire");

        }

        [Fact]
        public async Task VehicleViewModel_ShouldBeInvalid_WhenYearIsTooOld()
        {
            //Arrange
            VehicleViewModel vehicule = CreateValidVehicleViewModel();
            vehicule.Year = 1979;
            var validationContext = new ValidationContext(vehicule);
            var validationResults = new List<ValidationResult>();

            //Act
            bool isValid = Validator.TryValidateObject(vehicule, validationContext, validationResults, validateAllProperties: true);

            //Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains(validationResults, v => v.ErrorMessage == "Année incorrecte : cette année est trop ancienne!");

        }


        [Fact]
        public async Task VehicleViewModel_ShouldBeInvalid_WhenYearIsInTheFuture()
        {
            //Arrange
            VehicleViewModel vehicule = CreateValidVehicleViewModel();
            vehicule.Year = (DateTime.Now.Year + 1);
            var validationContext = new ValidationContext(vehicule);
            var validationResults = new List<ValidationResult>();

            //Act
            bool isValid = Validator.TryValidateObject(vehicule, validationContext, validationResults, validateAllProperties: true);

            //Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains(validationResults, v => v.ErrorMessage == "Année incorrecte : oups, cette année est futuriste!");

        }


        [Fact]
        public async Task VehicleViewModel_ShouldBeInvalid_WhenTrimIDIsNull()
        {
            //Arrange
            VehicleViewModel vehicule = CreateValidVehicleViewModel();
            vehicule.TrimID = null;
            var validationContext = new ValidationContext(vehicule);
            var validationResults = new List<ValidationResult>();

            //Act
            bool isValid = Validator.TryValidateObject(vehicule, validationContext, validationResults, validateAllProperties: true);

            //Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains(validationResults, v => v.ErrorMessage == "Finition obligatoire");
        }

        [Fact]
        public async Task VehicleViewModel_ShouldBeInvalid_WhenTrimIDIsZero()
        {
            //Arrange
            VehicleViewModel vehicule = CreateValidVehicleViewModel();
            vehicule.TrimID = 0;
            var validationContext = new ValidationContext(vehicule);
            var validationResults = new List<ValidationResult>();

            //Act
            bool isValid = Validator.TryValidateObject(vehicule, validationContext, validationResults, validateAllProperties: true);

            //Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains(validationResults, v => v.ErrorMessage == "Finition obligatoire");
        }

        [Fact]
        public async Task VehicleViewModel_ShouldBeInvalid_WhenPurchaseDateIsNull()
        {
            //Arrange
            VehicleViewModel vehicule = CreateValidVehicleViewModel();
            vehicule.PurchaseDate = null;
            var validationContext = new ValidationContext(vehicule);
            var validationResults = new List<ValidationResult>();

            //Act
            bool isValid = Validator.TryValidateObject(vehicule, validationContext, validationResults, validateAllProperties: true);

            //Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains(validationResults, v => v.ErrorMessage == "Date d'achat obligatoire");
        }


        [Fact]
        public async Task VehicleViewModel_ShouldBeInvalid_WhenPurchasePriceIsNull()
        {
            //Arrange
            VehicleViewModel vehicule = CreateValidVehicleViewModel();
            vehicule.PurchasePrice = null;
            var validationContext = new ValidationContext(vehicule);
            var validationResults = new List<ValidationResult>();

            //Act
            bool isValid = Validator.TryValidateObject(vehicule, validationContext, validationResults, validateAllProperties: true);

            //Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains(validationResults, v => v.ErrorMessage == "Prix d'achat obligatoire");
        }

        [Fact]
        public async Task VehicleViewModel_ShouldBeInvalid_WhenPurchasePriceIsNegative()
        {
            //Arrange
            VehicleViewModel vehicule = CreateValidVehicleViewModel();
            vehicule.PurchasePrice = -5600;
            var validationContext = new ValidationContext(vehicule);
            var validationResults = new List<ValidationResult>();

            //Act
            bool isValid = Validator.TryValidateObject(vehicule, validationContext, validationResults, validateAllProperties: true);

            //Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains(validationResults, v => v.ErrorMessage == "Le prix d'achat ne peut pas être négatif");
        }


        [Fact]
        public async Task VehicleViewModel_ShouldBeValid_WhenInputIsValid()
        {
            //Arrange
            VehicleViewModel vehicule = CreateValidVehicleViewModel();
            var validationContext = new ValidationContext(vehicule);
            var validationResults = new List<ValidationResult>();

            //Act
            bool isValid = Validator.TryValidateObject(vehicule, validationContext, validationResults, validateAllProperties: true);

            //Assert
            Assert.True(isValid);
            Assert.Empty(validationResults);

        }


        private VehicleViewModel CreateValidVehicleViewModel()
        {
            return new VehicleViewModel()
            {
                VINCode = "VF123456789876543",
                Year = DateTime.Now.Year,
                TrimID = 1,
                PurchaseDate = new DateOnly(2026, 3, 15),
                PurchasePrice = 5600

            };
        }
    }
}
