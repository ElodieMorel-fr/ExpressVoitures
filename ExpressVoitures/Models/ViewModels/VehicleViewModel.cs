using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Validation;
using System.ComponentModel.DataAnnotations;

namespace ExpressVoitures.Models.ViewModels
{
    public class VehicleViewModel
    {
        private Vehicle? _vehicle;
        public VehicleViewModel(Vehicle? vehicle = null)
        {
            _vehicle = vehicle;            
            
            VINCode = vehicle?.VINCode??string.Empty;
            Year = vehicle?.Year;
            TrimID = vehicle?.TrimID;
            PurchaseDate = vehicle?.VehicleFile?.PurchaseDate;
            PurchasePrice = vehicle?.VehicleFile?.PurchasePrice;
            RepairDetails = vehicle?.VehicleFile?.RepairDetails;
            SaleAvailabilityDate = vehicle?.VehicleFile?.SaleAvailabilityDate;
            RepairCost = vehicle?.VehicleFile?.RepairCost;
            SaleDate = vehicle?.VehicleFile?.SaleDate;
            VehicleFileID = vehicle?.VehicleFile?.VehicleFileID ?? 0;
            TrimName = vehicle?.Trim?.TrimName ?? string.Empty;
            ModelName = vehicle?.Trim?.Model?.ModelName ?? string.Empty;
            BrandName = vehicle?.Trim?.Model?.Brand?.BrandName?? string.Empty;
            SalePrice = vehicle?.VehicleFile?.SalePrice??null;
           
        }

        [Required(ErrorMessage ="Code VIN obligatoire")]
        [StringLength(17, MinimumLength =17, ErrorMessage ="Le code VIN doit contenir 17 caractères")]
        [Display(Name ="Code VIN")]
        public string VINCode { get; set; }

        [Required(ErrorMessage = "Année obligatoire")]
        [VehicleYearValidationAttribute]
        [Display(Name = "Année")]
        public int? Year { get; set; }


        [Required(ErrorMessage ="Finition obligatoire")]
        [Range(1, int.MaxValue,ErrorMessage ="Finition obligatoire")]
        public int? TrimID { get; set; }        

        [Required(ErrorMessage ="Date d'achat obligatoire")]
        [Display(Name = "Date d'achat")]        
        public DateOnly? PurchaseDate { get; set; }


        [Required(ErrorMessage = "Prix d'achat obligatoire")]
        [DisplayFormat(DataFormatString ="{0:C2}", ApplyFormatInEditMode = false)]
        [NotNegativeValidationAttribute(ErrorMessage ="Le prix d'achat ne peut pas être négatif")]
        [Display(Name = "Prix d'achat")]
        public decimal? PurchasePrice { get; set; }

        [Display(Name = "Réparations")]
        public string? RepairDetails { get; set; }

        [Display(Name = "Coûts de réparation")]
        [DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        public decimal? RepairCost { get; set; }

        [Display(Name = "Date de disponibilité à la vente")]
        public DateOnly? SaleAvailabilityDate { get; set; }

        [Display(Name = "Date de vente")]
        public DateOnly? SaleDate { get; set; }

        public int VehicleFileID { get; init; }

        [Display(Name = "Finition")]
        public string TrimName { get; private set; }

        [Display(Name = "Modèle")]
        public string ModelName { get; private set; }

        [Display(Name = "Marque")]
        public string BrandName { get; private set; }

        [Display(Name = "Prix de vente")]
        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal? SalePrice { get; private set; }

    }
}
