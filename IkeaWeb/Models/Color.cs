using System.ComponentModel.DataAnnotations;

namespace IkeaWeb.Models;

public class Color
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(7)]
    public string? HexCode { get; set; }

    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}