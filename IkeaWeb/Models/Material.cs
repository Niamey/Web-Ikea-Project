using System.ComponentModel.DataAnnotations;

namespace IkeaWeb.Models;

public class Material
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}