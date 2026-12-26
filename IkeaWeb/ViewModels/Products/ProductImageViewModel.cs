namespace IkeaWeb.ViewModels.Products;

public class ProductImageViewModel
{
    public string ImageUrl { get; set; } = string.Empty;

    public string AltText { get; set; } = string.Empty;

    public bool IsMain { get; set; }
}