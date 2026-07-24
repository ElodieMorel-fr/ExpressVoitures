using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace ExpressVoitures.Models.ViewModels
{
    public class DecimalByCultureAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value != null)
            {
                
                if (Decimal.TryParse(value.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out _))
                {
                    if (!Decimal.TryParse(value.ToString(), NumberStyles.Number, CultureInfo.CurrentCulture, out _))                    
                    {

                        return new ValidationResult($"{ErrorMessageString} : le séparateur de décimal doit être un(e) '{CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator}'");
                    }
                }
                else
                    return new ValidationResult($"{ErrorMessageString} : merci de renseigner un nombre");

            }
            return ValidationResult.Success;


        }
    }
}
