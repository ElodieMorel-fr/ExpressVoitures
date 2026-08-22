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

        public SettingViewModel? Parent { get; set; }

        public FormAction? FormAction { get; set; }

        public void SetParent(int id, string name, int? parentId = null)
        {
            Parent = new SettingViewModel() { Id = id, Name = name, ParentId = parentId };            

        }
    }
}
