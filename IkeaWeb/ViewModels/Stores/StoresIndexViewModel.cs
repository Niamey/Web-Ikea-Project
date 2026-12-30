namespace IkeaWeb.ViewModels.Stores;

public class StoresIndexViewModel
{
    public string? Search { get; set; }

    public List<StoreViewModel> Stores { get; set; }
        = new();

    public StoreViewModel? SelectedStore { get; set; }
}