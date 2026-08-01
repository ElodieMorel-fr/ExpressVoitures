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
        [Required(ErrorMessage = "L'image est obligatoire")]
        public string? PhotoUrl { get; set; }
                
        public IFormFile? PhotoFile { get; set; }

        [Display(Name = "Prix de vente")]
        public string SalePrice { get; init; } = string.Empty;

        public FormAction FormAction { get; set; } = FormAction.Create;

        [Display(Name = "Réactiver l'annonce")]
        public bool IsAvailable { get; init; } = true;

        [Display(Name = "Année")]
        public string Year { get; set; } = string.Empty;

    }
}
