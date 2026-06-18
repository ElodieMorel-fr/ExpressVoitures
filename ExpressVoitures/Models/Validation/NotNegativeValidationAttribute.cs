using System.ComponentModel.DataAnnotations;

namespace ExpressVoitures.Models.Validation
{
    public class NotNegativeValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value != null)
            {
                if (value is decimal decimalValue)
                    if (decimalValue < 0)
                        return new ValidationResult(ErrorMessage);

            }

            return ValidationResult.Success;

        }
    }
}
