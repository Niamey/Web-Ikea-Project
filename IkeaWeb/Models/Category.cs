using System.ComponentModel.DataAnnotations;

namespace IkeaWeb.Models;

public class Category
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public int? ParentId { get; set; }

    public Category? Parent { get; set; }

    public ICollection<Category> Subcategories { get; set; }
        = new List<Category>();

    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}