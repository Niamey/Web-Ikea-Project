using IkeaWeb.ViewModels.Catalog;

namespace IkeaWeb.ViewModels.Products;

public class ProductDetailsViewModel
{
    public ProductCardViewModel Product { get; set; } = new();

    public int CategoryId { get; set; }

    public string? Dimensions { get; set; }

    public string ColorName { get; set; } = string.Empty;

    public string? ColorHexCode { get; set; }

    public string MaterialName { get; set; } = string.Empty;

    public List<string> Rooms { get; set; } = new();

    public List<ProductImageViewModel> Images { get; set; }
        = new();
}