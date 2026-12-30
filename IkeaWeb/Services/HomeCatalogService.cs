using IkeaWeb.Data;
using IkeaWeb.Models;
using IkeaWeb.ViewModels.Catalog;
using IkeaWeb.ViewModels.Collections;
using IkeaWeb.ViewModels.Content;
using IkeaWeb.ViewModels.Home;
using Microsoft.EntityFrameworkCore;

namespace IkeaWeb.Services;

public class HomeCatalogService
{
    private readonly ApplicationContext _context;

    public HomeCatalogService(ApplicationContext context)
    {
        _context = context;
    }

    public async Task<HomeCatalogViewModel> GetHomeDataAsync(
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;


        var productsQuery = _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive);

        var banners = await _context.Banners
            .AsNoTracking()
            .Where(b =>
                b.IsActive &&
                (!b.StartsAtUtc.HasValue ||
                 b.StartsAtUtc.Value <= now) &&
                (!b.EndsAtUtc.HasValue ||
                 b.EndsAtUtc.Value > now))
            .OrderBy(b => b.SortOrder)
            .ThenBy(b => b.Id)
            .Take(5)
            .Select(b => new BannerViewModel
            {
                Id = b.Id,
                Title = b.Title,
                Description = b.Description,

                ImageUrl = b.ImageUrl
                    ?? "/images/placeholder.svg",

                ButtonText = b.ButtonText,
                LinkUrl = b.LinkUrl
            })
            .ToListAsync(cancellationToken);


        var featuredProducts = await GetProductCardsAsync(
            productsQuery
                .Where(p => p.IsFeatured)
                .OrderByDescending(p => p.Popularity)
                .ThenBy(p => p.Id),
            cancellationToken);


        var popularProducts = await GetProductCardsAsync(
            productsQuery
                .OrderByDescending(p => p.Popularity)
                .ThenBy(p => p.Id),
            cancellationToken);


        var newProducts = await GetProductCardsAsync(
            productsQuery
                .OrderByDescending(p => p.CreatedAt)
                .ThenBy(p => p.Id),
            cancellationToken);


        var discountedProducts = await GetProductCardsAsync(
            productsQuery
                .Where(p =>
                    p.OldPrice.HasValue &&
                    p.OldPrice.Value > p.Price)
                .OrderByDescending(p =>
                    (p.OldPrice!.Value - p.Price) /
                    p.OldPrice.Value)
                .ThenBy(p => p.Id),
            cancellationToken);


        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => c.ParentId == null)
            .OrderBy(c => c.Name)
            .Select(c => new CategoryViewModel
            {
                Id = c.Id,
                Name = c.Name,

                ImageUrl = c.ImageUrl
                    ?? "/images/placeholder.svg",

                ParentId = c.ParentId
            })
            .ToListAsync(cancellationToken);


        var rooms = await _context.Rooms
            .AsNoTracking()
            .OrderBy(r => r.Name)
            .Select(r => new RoomViewModel
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,

                ImageUrl = r.ImageUrl
                    ?? "/images/placeholder.svg"
            })
            .ToListAsync(cancellationToken);


        var collectionsQuery = _context.Collections
            .AsNoTracking()
            .Where(c => c.IsActive);


        var featuredCollections =
            await GetCollectionCardsAsync(
                collectionsQuery
                    .Where(c => c.IsFeatured)
                    .OrderByDescending(c => c.CreatedAt)
                    .ThenBy(c => c.Id),
                cancellationToken);


        var newCollections =
            await GetCollectionCardsAsync(
                collectionsQuery
                    .OrderByDescending(c => c.CreatedAt)
                    .ThenBy(c => c.Id),
                cancellationToken);


        var articles = await _context.Articles
            .AsNoTracking()
            .Where(a =>
                a.IsPublished &&
                a.PublishedAt <= now)
            .OrderByDescending(a => a.PublishedAt)
            .ThenBy(a => a.Id)
            .Take(4)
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
            .ToListAsync(cancellationToken);


        return new HomeCatalogViewModel
        {
            Banners = banners,

            FeaturedProducts = featuredProducts,
            PopularProducts = popularProducts,
            NewProducts = newProducts,
            DiscountedProducts = discountedProducts,

            Categories = categories,
            Rooms = rooms,

            FeaturedCollections = featuredCollections,
            NewCollections = newCollections,

            Articles = articles
        };
    }


    private async Task<List<ProductCardViewModel>>
        GetProductCardsAsync(
            IQueryable<Product> query,
            CancellationToken cancellationToken)
    {
        return await query
            .Take(8)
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
            .ToListAsync(cancellationToken);
    }

    private async Task<List<CollectionCardViewModel>>
        GetCollectionCardsAsync(
            IQueryable<Collection> query,
            CancellationToken cancellationToken)
    {
        return await query
            .Take(6)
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
            .ToListAsync(cancellationToken);
    }
}