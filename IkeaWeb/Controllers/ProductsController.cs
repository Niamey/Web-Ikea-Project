using IkeaWeb.Data;
using IkeaWeb.ViewModels.Catalog;
using IkeaWeb.ViewModels.Products;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IkeaWeb.Controllers;

public class ProductsController : Controller
{
    private readonly ApplicationContext _context;

    public ProductsController(ApplicationContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Color)
            .Include(p => p.Material)
            .Include(p => p.Images)
            .Include(p => p.ProductRooms)
                .ThenInclude(pr => pr.Room)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p =>
                p.Id == id && p.IsActive);

        if (product == null)
        {
            return NotFound();
        }

        var images = product.Images
            .OrderByDescending(i => i.IsMain)
            .ThenBy(i => i.SortOrder)
            .ThenBy(i => i.Id)
            .Select(i => new ProductImageViewModel
            {
                ImageUrl = i.ImageUrl,
                AltText = i.AltText ?? product.Name,
                IsMain = i.IsMain
            })
            .ToList();

        if (!images.Any())
        {
            images.Add(new ProductImageViewModel
            {
                ImageUrl = "/images/placeholder.svg",
                AltText = product.Name,
                IsMain = true
            });
        }

        var model = new ProductDetailsViewModel
        {
            Product = new ProductCardViewModel
            {
                Id = product.Id,
                Name = product.Name,
                ArticleNumber = product.ArticleNumber,
                Description = product.Description,
                Price = product.Price,
                OldPrice = product.OldPrice,
                StockQuantity = product.StockQuantity,
                IsFeatured = product.IsFeatured,
                CategoryName = product.Category.Name,
                ImageUrl = images[0].ImageUrl
            },

            CategoryId = product.CategoryId,
            Dimensions = product.Dimensions,
            ColorName = product.Color.Name,
            ColorHexCode = product.Color.HexCode,
            MaterialName = product.Material.Name,

            Rooms = product.ProductRooms
                .Select(pr => pr.Room.Name)
                .OrderBy(name => name)
                .ToList(),

            Images = images
        };

        return View(model);
    }
}