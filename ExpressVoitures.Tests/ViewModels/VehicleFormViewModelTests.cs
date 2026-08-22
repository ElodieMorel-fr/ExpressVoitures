using ExpressVoitures.Models.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace ExpressVoitures.Tests.ViewModels
{
    public class VehicleFormViewModelTests
    {
        [Fact]
        public async Task VehicleFormViewModel_ShouldBeInvalid_WhenVINCodeIsEmpty()
        {
            //Arrange
            VehicleFormViewModel vehicule = CreateValidVehicleFormViewModel();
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
        public async Task VehicleFormViewModel_ShouldBeInvalid_WhenVINCodeLengthIsNot17()
        {
            //Arrange
            VehicleFormViewModel vehicule = CreateValidVehicleFormViewModel();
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
        public async Task VehicleFormViewModel_ShouldBeInvalid_WhenYearIsNull()
        {
            //Arrange
            VehicleFormViewModel vehicule = CreateValidVehicleFormViewModel();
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
        public async Task VehicleFormViewModel_ShouldBeInvalid_WhenYearIsTooOld()
        {
            //Arrange
            VehicleFormViewModel vehicule = CreateValidVehicleFormViewModel();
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
        public async Task VehicleFormViewModel_ShouldBeInvalid_WhenYearIsInTheFuture()
        {
            //Arrange
            VehicleFormViewModel vehicule = CreateValidVehicleFormViewModel();
            vehicule.Year = (DateTime.Now.Year + 1);
            var validationContext = new ValidationContext(vehicule);
            var validationResults = new List<ValidationResult>();

            //Act
            bool isValid = Validator.TryValidateObject(vehicule, validationContext, validationResults, validateAllProperties: true);

            //Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains(validationResults, v => v.ErrorMessage == "Année incorrecte : cette année est dans le future!");

        }


        [Fact]
        public async Task VehicleFormViewModel_ShouldBeInvalid_WhenTrimIDIsNull()
        {
            //Arrange
            VehicleFormViewModel vehicule = CreateValidVehicleFormViewModel();
            vehicule.SelectedTrimID = null;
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
        public async Task VehicleFormViewModel_ShouldBeInvalid_WhenTrimIDIsZero()
        {
            //Arrange
            VehicleFormViewModel vehicule = CreateValidVehicleFormViewModel();
            vehicule.SelectedTrimID = 0;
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
        public async Task VehicleFormViewModel_ShouldBeInvalid_WhenPurchaseDateIsNull()
        {
            //Arrange
            VehicleFormViewModel vehicule = CreateValidVehicleFormViewModel();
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
        public async Task VehicleFormViewModel_ShouldBeInvalid_WhenPurchasePriceIsNull()
        {
            //Arrange
            VehicleFormViewModel vehicule = CreateValidVehicleFormViewModel();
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
        public async Task VehicleFormViewModel_ShouldBeInvalid_WhenPurchasePriceIsNegative()
        {
            //Arrange
            VehicleFormViewModel vehicule = CreateValidVehicleFormViewModel();
            vehicule.PurchasePrice = "-5600";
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
        public async Task VehicleFormViewModel_ShouldBeValid_WhenInputIsValid()
        {
            //Arrange
            VehicleFormViewModel vehicule = CreateValidVehicleFormViewModel();
            var validationContext = new ValidationContext(vehicule);
            var validationResults = new List<ValidationResult>();

            //Act
            bool isValid = Validator.TryValidateObject(vehicule, validationContext, validationResults, validateAllProperties: true);

            //Assert
            Assert.True(isValid);
            Assert.Empty(validationResults);

        }


        private VehicleFormViewModel CreateValidVehicleFormViewModel()
        {           
            return new VehicleFormViewModel()
            {
                VINCode = "VF123456789876543",
                Year = DateTime.Now.Year,
                SelectedBrandID=1,
                SelectedModelID=1,
                SelectedTrimID = 1,
                PurchaseDate = new DateOnly(2026, 3, 15),
                PurchasePrice = "5600"

            };
        }
    }
}
