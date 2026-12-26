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
        string? search,
        int? categoryId,
        int? roomId,
        int? colorId,
        int? materialId,
        decimal? minPrice,
        decimal? maxPrice,
        bool inStockOnly = false,
        string? sortBy = "name",
        int page = 1)
    {
        const int pageSize = 8;

        var query = _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive);


        search = search?.Trim();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                p.Name.Contains(search) ||
                p.ArticleNumber.Contains(search));
        }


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


        if (colorId.HasValue)
        {
            query = query.Where(p =>
                p.ColorId == colorId.Value);
        }


        if (materialId.HasValue)
        {
            query = query.Where(p =>
                p.MaterialId == materialId.Value);
        }


        if (minPrice.HasValue && minPrice.Value < 0)
        {
            ModelState.AddModelError(
                nameof(minPrice),
                "Мінімальна ціна не може бути від'ємною.");
        }

        if (maxPrice.HasValue && maxPrice.Value < 0)
        {
            ModelState.AddModelError(
                nameof(maxPrice),
                "Максимальна ціна не може бути від'ємною.");
        }

        if (minPrice.HasValue &&
            maxPrice.HasValue &&
            minPrice.Value > maxPrice.Value)
        {
            ModelState.AddModelError(
                nameof(minPrice),
                "Мінімальна ціна не може перевищувати максимальну.");
        }


        if (minPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price >= minPrice.Value);
        }


        if (maxPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price <= maxPrice.Value);
        }


        if (inStockOnly)
        {
            query = query.Where(p =>
                p.StockQuantity > 0);
        }


        if (!ModelState.IsValid)
        {
            query = query.Where(p => false);
        }


        sortBy = sortBy switch
        {
            "price_asc" => "price_asc",
            "price_desc" => "price_desc",
            "popular" => "popular",
            "newest" => "newest",
            _ => "name"
        };


        var orderedQuery = sortBy switch
        {
            "price_asc" => query
                .OrderBy(p => p.Price)
                .ThenBy(p => p.Id),

            "price_desc" => query
                .OrderByDescending(p => p.Price)
                .ThenBy(p => p.Id),

            "popular" => query
                .OrderByDescending(p => p.Popularity)
                .ThenBy(p => p.Id),

            "newest" => query
                .OrderByDescending(p => p.CreatedAt)
                .ThenBy(p => p.Id),

            _ => query
                .OrderBy(p => p.Name)
                .ThenBy(p => p.Id)
        };


        var totalProducts = await query.CountAsync();

        var totalPages = Math.Max(
            1,
            (int)Math.Ceiling(
                (double)totalProducts / pageSize));


        page = Math.Clamp(page, 1, totalPages);


        var products = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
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


        var colors = await _context.Colors
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new FilterOptionViewModel
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync();


        var materials = await _context.Materials
            .AsNoTracking()
            .OrderBy(m => m.Name)
            .Select(m => new FilterOptionViewModel
            {
                Id = m.Id,
                Name = m.Name
            })
            .ToListAsync();


        var model = new CatalogViewModel
        {
            Products = products,
            Categories = categories,
            Rooms = rooms,
            Colors = colors,
            Materials = materials,

            Search = search,
            CategoryId = categoryId,
            RoomId = roomId,
            ColorId = colorId,
            MaterialId = materialId,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            InStockOnly = inStockOnly,
            SortBy = sortBy,

            Page = page,
            PageSize = pageSize,
            TotalProducts = totalProducts
        };

        return View(model);
    }
}