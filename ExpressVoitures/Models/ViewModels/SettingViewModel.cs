using ExpressVoitures.Models.ViewModels.Enums;
using System.ComponentModel.DataAnnotations;

namespace ExpressVoitures.Models.ViewModels
{
    public class SettingViewModel
    {
        public int Id { get; init; }

        [Display(Name = "Nom")]
        [Required(ErrorMessage ="Merci de renseigner un nom")]
        public string Name { get; set; } = string.Empty;

        public int? ParentId { get; init; }

        public string? ParentName { get; init; }

        public FormAction? FormAction { get; set; }
    }
}
