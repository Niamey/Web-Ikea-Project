using IkeaWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IkeaWeb.Controllers;

public class SearchController : Controller
{
    private readonly ApplicationContext _context;

    public SearchController(ApplicationContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Suggestions(
        string? q,
        CancellationToken cancellationToken)
    {
        q = q?.Trim();

        if (string.IsNullOrWhiteSpace(q) ||
            q.Length < 2 ||
            q.Length > 100)
        {
            return Json(Array.Empty<object>());
        }

        var products = await _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive &&
                (p.Name.Contains(q) ||
                 p.ArticleNumber.Contains(q)))
            .OrderByDescending(p =>
                p.ArticleNumber == q)
            .ThenByDescending(p =>
                p.Name.StartsWith(q))
            .ThenByDescending(p => p.Popularity)
            .ThenBy(p => p.Id)
            .Take(6)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.ArticleNumber,
                p.Price,

                ImageUrl = p.Images
                    .OrderByDescending(i => i.IsMain)
                    .ThenBy(i => i.SortOrder)
                    .ThenBy(i => i.Id)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault()
                    ?? "/images/placeholder.svg"
            })
            .ToListAsync(cancellationToken);

        var result = products.Select(p => new
        {
            id = p.Id,
            name = p.Name,
            articleNumber = p.ArticleNumber,
            price = p.Price,
            imageUrl = p.ImageUrl,

            url = Url.Action(
                "Details",
                "Products",
                new { id = p.Id })
        });

        return Json(result);
    }
}