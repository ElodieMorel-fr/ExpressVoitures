using System.ComponentModel.DataAnnotations;

namespace ExpressVoitures.Models.ViewModels
{
    public class SettingListViewModel
    {
        public int? ParentID { get; init; }

        public string? ParentName { get; init; }

        public int? GrandParentID { get; init; }

        public string? GrandParentName { get; init; }

        public List<SettingItem> SettingItems { get; set; } = new();

        public class SettingItem
        {
            public int Id { get; init; }

            [Display(Name = "Nom")]
            public string Name { get; set; } = string.Empty;
        }

    }
}
