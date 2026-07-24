namespace ExpressVoitures.Models.ViewModels
{
    public class SettingListViewModel
    {
        public int? ParentID { get; init; }

        public string? ParentName { get; init; }

        public List<SettingViewModel> Settings { get; set; } = new();

    }
}
