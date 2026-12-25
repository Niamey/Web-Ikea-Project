using System.ComponentModel.DataAnnotations;

namespace IkeaWeb.Models;

public class Room
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public ICollection<ProductRoom> ProductRooms { get; set; }
        = new List<ProductRoom>();
}