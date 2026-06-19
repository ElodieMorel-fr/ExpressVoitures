using ExpressVoitures.Models.Validation;
using System.ComponentModel.DataAnnotations;

namespace ExpressVoitures.Models.ViewModels
{
    public class VehicleViewModel
    {        

        [Required(ErrorMessage ="Code VIN obligatoire")]
        [StringLength(17, MinimumLength =17, ErrorMessage ="Le code VIN doit contenir 17 caractères")]
        public string VINCode { get; set; } = "";

        [Required(ErrorMessage = "Année obligatoire")]
        [VehicleYearValidationAttribute]
        public int? Year { get; set; }


        [Required(ErrorMessage ="Finition obligatoire")]
        [Range(1, int.MaxValue,ErrorMessage ="Finition obligatoire")]
        public int? TrimID { get; set; }

        [Required(ErrorMessage ="Date d'achat obligatoire")]
        public DateOnly? PurchaseDate { get; set; }


        [Required(ErrorMessage = "Prix d'achat obligatoire")]
        [DisplayFormat(DataFormatString ="{0:N2}", ApplyFormatInEditMode = false)]
        [NotNegativeValidationAttribute(ErrorMessage ="Le prix d'achat ne peut pas être négatif")]
        public decimal? PurchasePrice { get; set; }

        public string? RepairDetails { get; set; }

        public decimal? RepairCost { get; set; }

        public DateOnly? SaleAvailabilityDate { get; set; }

        public DateOnly? SaleDate { get; set; }

    }
}
