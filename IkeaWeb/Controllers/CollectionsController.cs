using IkeaWeb.Data;
using IkeaWeb.ViewModels.Catalog;
using IkeaWeb.ViewModels.Collections;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IkeaWeb.Controllers;

public class CollectionsController : Controller
{
    private readonly ApplicationContext _context;

    public CollectionsController(ApplicationContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var collections = await _context.Collections
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderByDescending(c => c.IsFeatured)
            .ThenByDescending(c => c.CreatedAt)
            .ThenBy(c => c.Id)
            .Select(c => new CollectionCardViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,

                ImageUrl = c.ImageUrl
                    ?? "/images/placeholder.svg",

                IsFeatured = c.IsFeatured,

                ProductCount = c.CollectionProducts
                    .Count(cp => cp.Product.IsActive)
            })
            .ToListAsync();

        return View(collections);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var collection = await _context.Collections
            .AsNoTracking()
            .Where(c => c.Id == id && c.IsActive)
            .Select(c => new CollectionCardViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,

                ImageUrl = c.ImageUrl
                    ?? "/images/placeholder.svg",

                IsFeatured = c.IsFeatured,

                ProductCount = c.CollectionProducts
                    .Count(cp => cp.Product.IsActive)
            })
            .FirstOrDefaultAsync();

        if (collection == null)
        {
            return NotFound();
        }

        var products = await _context.CollectionProducts
            .AsNoTracking()
            .Where(cp =>
                cp.CollectionId == id &&
                cp.Product.IsActive)
            .OrderBy(cp => cp.SortOrder)
            .ThenBy(cp => cp.ProductId)
            .Select(cp => new ProductCardViewModel
            {
                Id = cp.Product.Id,
                Name = cp.Product.Name,
                ArticleNumber = cp.Product.ArticleNumber,
                Description = cp.Product.Description,
                Price = cp.Product.Price,
                OldPrice = cp.Product.OldPrice,
                StockQuantity = cp.Product.StockQuantity,
                IsFeatured = cp.Product.IsFeatured,
                CategoryName = cp.Product.Category.Name,

                ImageUrl = cp.Product.Images
                    .OrderByDescending(i => i.IsMain)
                    .ThenBy(i => i.SortOrder)
                    .ThenBy(i => i.Id)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault()
                    ?? "/images/placeholder.svg"
            })
            .ToListAsync();

        var model = new CollectionDetailsViewModel
        {
            Collection = collection,
            Products = products
        };

        return View(model);
    }
}