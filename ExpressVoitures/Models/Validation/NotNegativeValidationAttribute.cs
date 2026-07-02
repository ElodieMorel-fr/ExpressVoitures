using System.ComponentModel.DataAnnotations;

namespace ExpressVoitures.Models.Validation
{
    public class NotNegativeValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value != null)
            {
                if(decimal.TryParse(value.ToString(), out decimal decimalValue))
                {
                    if (decimalValue < 0)
                        return new ValidationResult(ErrorMessage);
                }                   
                else
                    return new ValidationResult("Format incorrecte");

            }

            return ValidationResult.Success;

        }
    }
}
