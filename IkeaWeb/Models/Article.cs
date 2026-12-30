using System.ComponentModel.DataAnnotations;

namespace IkeaWeb.Models;

public class Article
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Slug { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Summary { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsPublished { get; set; }

    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;

    public int ArticleCategoryId { get; set; }

    public ArticleCategory ArticleCategory { get; set; } = null!;
}