namespace IkeaWeb.ViewModels.Home;

public class BannerViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public string ButtonText { get; set; } = string.Empty;

    public string LinkUrl { get; set; } = string.Empty;
}