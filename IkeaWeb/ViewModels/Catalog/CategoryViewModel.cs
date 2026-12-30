namespace IkeaWeb.ViewModels.Catalog;

public class CategoryViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public int? ParentId { get; set; }
}