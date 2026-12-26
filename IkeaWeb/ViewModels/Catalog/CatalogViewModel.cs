namespace IkeaWeb.ViewModels.Catalog;

public class CatalogViewModel
{
    public List<ProductCardViewModel> Products { get; set; }
        = new();

    public List<CategoryViewModel> Categories { get; set; }
        = new();

    public List<RoomViewModel> Rooms { get; set; }
        = new();

    public List<FilterOptionViewModel> Colors { get; set; }
        = new();

    public List<FilterOptionViewModel> Materials { get; set; }
        = new();


    public string? Search { get; set; }


    public int? CategoryId { get; set; }

    public int? RoomId { get; set; }

    public int? ColorId { get; set; }

    public int? MaterialId { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public bool InStockOnly { get; set; }


    public string SortBy { get; set; } = "name";



    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 8;

    public int TotalProducts { get; set; }

    public int TotalPages =>
        Math.Max(
            1,
            (int)Math.Ceiling(
                (double)TotalProducts / PageSize));

    public bool HasPreviousPage => Page > 1;

    public bool HasNextPage => Page < TotalPages;
}