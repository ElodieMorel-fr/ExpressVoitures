using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;

namespace ExpressVoitures.Models.Validation
{
    public class VehicleYearValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return new ValidationResult("Année obligatoire");

            if(int.TryParse(value.ToString(), out int year))
            {
                if(year > DateTime.Now.Year)
                    return new ValidationResult("Année incorrecte : cette année est dans le future!");
                else if (year < 1980)
                    return new ValidationResult("Année incorrecte : cette année est trop ancienne!");

                return ValidationResult.Success;
            }
            else
                return new ValidationResult("Format incorrecte : l'année doit correspondre à un entier!");
            
        }
       
    }
}
