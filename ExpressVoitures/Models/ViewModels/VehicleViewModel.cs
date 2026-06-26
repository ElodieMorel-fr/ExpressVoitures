using ExpressVoitures.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace ExpressVoitures.Models.ViewModels
{
    public class VehicleViewModel
    {
        private Vehicle _vehicle;

        public VehicleViewModel(Vehicle vehicle)
        {
            _vehicle = vehicle;            
            
            VINCode = vehicle.VINCode??string.Empty;
            Year = vehicle.Year;
            TrimID = vehicle.TrimID;
            PurchaseDate = vehicle.VehicleFile?.PurchaseDate;
            PurchasePrice = vehicle.VehicleFile?.PurchasePrice;
            RepairDetails = vehicle.VehicleFile?.RepairDetails;
            SaleAvailabilityDate = vehicle.VehicleFile?.SaleAvailabilityDate;
            RepairCost = vehicle.VehicleFile?.RepairCost;
            SaleDate = vehicle.VehicleFile?.SaleDate;
            VehicleFileID = vehicle.VehicleFile?.VehicleFileID ?? 0;
            TrimName = vehicle.Trim?.TrimName ?? string.Empty;
            ModelName = vehicle.Trim?.Model?.ModelName ?? string.Empty;
            BrandName = vehicle.Trim?.Model?.Brand?.BrandName?? string.Empty;
            SalePrice = vehicle.VehicleFile?.SalePrice??null;
           
        }


        [Display(Name = "Code VIN")]
        public string VINCode { get; set; }

        [Display(Name = "Année")]
        public int Year { get; set; }
                
        public int TrimID { get; set; }        

        [Display(Name = "Date d'achat")]        
        public DateOnly? PurchaseDate { get; set; }


        [DisplayFormat(DataFormatString ="{0:C2}", ApplyFormatInEditMode = false)]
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
