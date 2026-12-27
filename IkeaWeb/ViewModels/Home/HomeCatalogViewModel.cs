using IkeaWeb.ViewModels.Catalog;
using IkeaWeb.ViewModels.Collections;
using IkeaWeb.ViewModels.Content;

namespace IkeaWeb.ViewModels.Home;

public class HomeCatalogViewModel
{
    public List<BannerViewModel> Banners { get; set; }
        = new();

    public List<ProductCardViewModel> FeaturedProducts { get; set; }
        = new();

    public List<ProductCardViewModel> PopularProducts { get; set; }
        = new();

    public List<ProductCardViewModel> NewProducts { get; set; }
        = new();

    public List<ProductCardViewModel> DiscountedProducts { get; set; }
        = new();

    public List<CategoryViewModel> Categories { get; set; }
        = new();

    public List<RoomViewModel> Rooms { get; set; }
        = new();

    public List<CollectionCardViewModel> FeaturedCollections { get; set; }
        = new();

    public List<CollectionCardViewModel> NewCollections { get; set; }
        = new();

    public List<ArticleViewModel> Articles { get; set; }
        = new();
}