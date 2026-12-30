namespace IkeaWeb.ViewModels.Catalog;

public class ProductCardViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ArticleNumber { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public decimal? OldPrice { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public int StockQuantity { get; set; }

    public bool IsFeatured { get; set; }

    public bool InStock => StockQuantity > 0;

    public bool HasDiscount =>
        OldPrice.HasValue && OldPrice.Value > Price;

    public int DiscountPercentage =>
        HasDiscount
            ? (int)Math.Round(
                (1 - Price / OldPrice!.Value) * 100)
            : 0;
}