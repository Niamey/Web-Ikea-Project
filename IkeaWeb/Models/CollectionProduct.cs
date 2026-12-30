namespace IkeaWeb.Models;

public class CollectionProduct
{
    public int CollectionId { get; set; }

    public Collection Collection { get; set; } = null!;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public int SortOrder { get; set; }
}