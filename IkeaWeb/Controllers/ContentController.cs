using IkeaWeb.Data;
using IkeaWeb.ViewModels.Content;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IkeaWeb.Controllers;

public class ContentController : Controller
{
    private readonly ApplicationContext _context;

    public ContentController(ApplicationContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<IActionResult> Index(string? category)
    {
        return await GetArticles(category);
    }


    [HttpGet]
    public async Task<IActionResult> Ideas()
    {
        return await GetArticles("ideas");
    }


    [HttpGet]
    public async Task<IActionResult> Design()
    {
        return await GetArticles("design");
    }


    [HttpGet]
    public async Task<IActionResult> News()
    {
        return await GetArticles("news");
    }


    [HttpGet]
    public async Task<IActionResult> Information()
    {
        return await GetArticles("information");
    }


    private async Task<IActionResult> GetArticles(
        string? category)
    {
        category = category?.Trim().ToLowerInvariant();

        var now = DateTime.UtcNow;

        var categories = await _context.ArticleCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new ArticleCategoryViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description
            })
            .ToListAsync();

        var query = _context.Articles
            .AsNoTracking()
            .Where(a =>
                a.IsPublished &&
                a.PublishedAt <= now);

        ArticleCategoryViewModel? selectedCategory = null;

        if (!string.IsNullOrWhiteSpace(category))
        {
            selectedCategory = categories
                .FirstOrDefault(c => c.Slug == category);

            if (selectedCategory == null)
            {
                return NotFound();
            }

            query = query.Where(a =>
                a.ArticleCategory.Slug == category);
        }

        var articles = await query
            .OrderByDescending(a => a.PublishedAt)
            .ThenBy(a => a.Id)
            .Select(a => new ArticleViewModel
            {
                Id = a.Id,
                Title = a.Title,
                Slug = a.Slug,
                Summary = a.Summary,

                ImageUrl = a.ImageUrl
                    ?? "/images/placeholder.svg",

                CategoryName = a.ArticleCategory.Name,
                CategorySlug = a.ArticleCategory.Slug,
                PublishedAt = a.PublishedAt
            })
            .ToListAsync();

        var model = new ContentIndexViewModel
        {
            Title = selectedCategory?.Name
                ?? "Корисний контент",

            Description = selectedCategory?.Description
                ?? "Ідеї, новинки та поради для вашого дому.",

            SelectedCategory = selectedCategory?.Slug,

            Articles = articles,

            Categories = categories
        };

        return View("Index", model);
    }


    [HttpGet]
    public async Task<IActionResult> Details(string? slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return NotFound();
        }

        var now = DateTime.UtcNow;

        var article = await _context.Articles
            .AsNoTracking()
            .Where(a =>
                a.Slug == slug &&
                a.IsPublished &&
                a.PublishedAt <= now)
            .Select(a => new ArticleViewModel
            {
                Id = a.Id,
                Title = a.Title,
                Slug = a.Slug,
                Summary = a.Summary,
                Body = a.Body,

                ImageUrl = a.ImageUrl
                    ?? "/images/placeholder.svg",

                CategoryName = a.ArticleCategory.Name,
                CategorySlug = a.ArticleCategory.Slug,
                PublishedAt = a.PublishedAt
            })
            .FirstOrDefaultAsync();

        if (article == null)
        {
            return NotFound();
        }

        return View(article);
    }
}