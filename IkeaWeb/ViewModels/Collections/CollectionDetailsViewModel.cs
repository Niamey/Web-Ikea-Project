using IkeaWeb.ViewModels.Catalog;

namespace IkeaWeb.ViewModels.Collections;

public class CollectionDetailsViewModel
{
    public CollectionCardViewModel Collection { get; set; }
        = new();

    public List<ProductCardViewModel> Products { get; set; }
        = new();
}