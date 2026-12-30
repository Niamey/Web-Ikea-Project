namespace IkeaWeb.Models;

public class ProductRoom
{
    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public int RoomId { get; set; }

    public Room Room { get; set; } = null!;
}