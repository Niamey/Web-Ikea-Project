namespace IkeaWeb.ViewModels.Content;

public class ContentIndexViewModel
{
    public string Title { get; set; } = "Корисний контент";

    public string? Description { get; set; }

    public string? SelectedCategory { get; set; }

    public List<ArticleViewModel> Articles { get; set; }
        = new();

    public List<ArticleCategoryViewModel> Categories { get; set; }
        = new();
}