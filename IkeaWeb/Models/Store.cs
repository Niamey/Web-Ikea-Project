using System.ComponentModel.DataAnnotations;

namespace IkeaWeb.Models;

public class Store
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Address { get; set; }

    [MaxLength(20)]
    public string? PostalCode { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public TimeOnly OpeningTime { get; set; } = new(9, 0);

    public TimeOnly? ClosingTime { get; set; }

    public bool IsActive { get; set; } = true;
}