using IkeaWeb.Data;
using IkeaWeb.ViewModels.Catalog;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IkeaWeb.Controllers;

public class CatalogController : Controller
{
    private readonly ApplicationContext _context;

    public CatalogController(ApplicationContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        int? categoryId,
        int? roomId)
    {
        var query = _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive);

        if (categoryId.HasValue)
        {
            query = query.Where(p =>
                p.CategoryId == categoryId.Value ||
                p.Category.ParentId == categoryId.Value);
        }

        if (roomId.HasValue)
        {
            query = query.Where(p =>
                p.ProductRooms.Any(pr =>
                    pr.RoomId == roomId.Value));
        }

        var products = await query
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Select(p => new ProductCardViewModel
            {
                Id = p.Id,
                Name = p.Name,
                ArticleNumber = p.ArticleNumber,
                Description = p.Description,
                Price = p.Price,
                OldPrice = p.OldPrice,
                StockQuantity = p.StockQuantity,
                IsFeatured = p.IsFeatured,
                CategoryName = p.Category.Name,

                ImageUrl = p.Images
                    .OrderByDescending(i => i.IsMain)
                    .ThenBy(i => i.SortOrder)
                    .ThenBy(i => i.Id)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault()
                    ?? "/images/placeholder.svg"
            })
            .ToListAsync();

        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryViewModel
            {
                Id = c.Id,
                Name = c.Name,
                ImageUrl = c.ImageUrl,
                ParentId = c.ParentId
            })
            .ToListAsync();

        var rooms = await _context.Rooms
            .AsNoTracking()
            .OrderBy(r => r.Name)
            .Select(r => new RoomViewModel
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                ImageUrl = r.ImageUrl
            })
            .ToListAsync();

        var model = new CatalogViewModel
        {
            Products = products,
            Categories = categories,
            Rooms = rooms,
            CategoryId = categoryId,
            RoomId = roomId,
            TotalProducts = products.Count
        };

        return View(model);
    }
}