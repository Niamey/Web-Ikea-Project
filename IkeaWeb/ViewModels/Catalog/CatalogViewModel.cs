namespace IkeaWeb.ViewModels.Catalog;

public class CatalogViewModel
{
    public List<ProductCardViewModel> Products { get; set; }
        = new();

    public List<CategoryViewModel> Categories { get; set; }
        = new();

    public List<RoomViewModel> Rooms { get; set; }
        = new();

    public int? CategoryId { get; set; }

    public int? RoomId { get; set; }

    public int TotalProducts { get; set; }
}