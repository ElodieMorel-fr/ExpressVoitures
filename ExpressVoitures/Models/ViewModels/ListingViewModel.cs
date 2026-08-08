using ExpressVoitures.Models.ViewModels.Enums;
using System.ComponentModel.DataAnnotations;

namespace ExpressVoitures.Models.ViewModels
{
    public class ListingViewModel
    {
        public int? VehicleFileID { get; init; }

        [Display(Name = "Marque")]
        public string BrandName { get; init; } = string.Empty;

        [Display(Name = "Modèle")]
        public string ModelName { get; init; } = string.Empty;

        [Display(Name = "Finition")]
        public string TrimName { get; init; } = string.Empty;

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Visuel*")]        
        public string? PhotoUrl { get; set; }
                
        public IFormFile? PhotoFile { get; set; }

        [Display(Name = "Prix de vente")]
        [Required(ErrorMessage ="Le prix de vente ne peut pas être obtenu : le coût des réparations de la voiture n'a pas été renseigné dans l'inventaire!")]
        public string SalePrice { get; init; } = string.Empty;

        public FormAction FormAction { get; set; } = FormAction.Create;

        [Display(Name = "Réactiver l'annonce")]
        public bool IsAvailable { get; init; } = true;

        [Display(Name = "Année")]
        public string Year { get; set; } = string.Empty;

        public string ReturnController { get; set; } = "Listing";

        public override string ToString()
        {
            return $"{Year} {BrandName.ToUpper()} {ModelName.ToUpper()} {TrimName.ToUpper()}";            
        }

    }
}
