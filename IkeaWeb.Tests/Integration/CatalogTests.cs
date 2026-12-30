using IkeaWeb.Controllers;
using IkeaWeb.Data;
using IkeaWeb.Tests.Helpers;
using IkeaWeb.ViewModels.Catalog;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace IkeaWeb.Tests.Integration;

public class CatalogTests
{

    [Theory]
    [InlineData("подушка", "IW-0003")]
    [InlineData("IW-0001", "IW-0001")]
    public async Task Search_ShouldReturnCorrectProduct(
        string search,
        string expectedArticle)
    {
        await using var database =
            await TestDatabase.CreateAsync();

        var model = await GetCatalogAsync(
            database.Context,
            search: search);

        var product = Assert.Single(model.Products);

        Assert.Equal(
            expectedArticle,
            product.ArticleNumber);
    }


    [Fact]
    public async Task Filters_ShouldWorkTogether()
    {
        await using var database =
            await TestDatabase.CreateAsync();

        var context = database.Context;

        var category = await context.Categories
            .SingleAsync(c => c.Name == "Текстиль");

        var room = await context.Rooms
            .SingleAsync(r => r.Name == "Спальня");

        var color = await context.Colors
            .SingleAsync(c => c.Name == "Білий");

        var material = await context.Materials
            .SingleAsync(m => m.Name == "Бавовна");

        var model = await GetCatalogAsync(
            context,
            categoryId: category.Id,
            roomId: room.Id,
            colorId: color.Id,
            materialId: material.Id,
            minPrice: 10m,
            maxPrice: 20m,
            inStockOnly: true);

        var product = Assert.Single(model.Products);

        Assert.Equal(
            "IW-0003",
            product.ArticleNumber);
    }


    [Fact]
    public async Task PriceFilter_ShouldReturnMatchingProducts()
    {
        await using var database =
            await TestDatabase.CreateAsync();

        var model = await GetCatalogAsync(
            database.Context,
            minPrice: 10m,
            maxPrice: 30m);

        Assert.Equal(8, model.TotalProducts);

        Assert.All(model.Products, product =>
        {
            Assert.InRange(product.Price, 10m, 30m);
        });
    }


    [Fact]
    public async Task StockFilter_ShouldExcludeUnavailableProducts()
    {
        await using var database =
            await TestDatabase.CreateAsync();

        var model = await GetCatalogAsync(
            database.Context,
            inStockOnly: true);

        Assert.Equal(14, model.TotalProducts);

        Assert.All(model.Products, product =>
        {
            Assert.True(product.InStock);
        });
    }


    [Theory]
    [InlineData("price_asc", "IW-0012")]
    [InlineData("price_desc", "IW-0001")]
    [InlineData("popular", "IW-0003")]
    [InlineData("newest", "IW-0016")]
    public async Task Sorting_ShouldReturnCorrectFirstProduct(
        string sortBy,
        string expectedArticle)
    {
        await using var database =
            await TestDatabase.CreateAsync();

        var model = await GetCatalogAsync(
            database.Context,
            sortBy: sortBy);

        Assert.NotEmpty(model.Products);

        Assert.Equal(
            expectedArticle,
            model.Products[0].ArticleNumber);
    }

    [Fact]
    public async Task Pagination_ShouldReturnDifferentProducts()
    {
        await using var database =
            await TestDatabase.CreateAsync();

        var firstPage = await GetCatalogAsync(
            database.Context,
            page: 1);

        var secondPage = await GetCatalogAsync(
            database.Context,
            page: 2);

        Assert.Equal(16, firstPage.TotalProducts);

        Assert.Equal(2, firstPage.TotalPages);

        Assert.Equal(8, firstPage.Products.Count);

        Assert.Equal(8, secondPage.Products.Count);

        var firstIds = firstPage.Products
            .Select(p => p.Id);

        var secondIds = secondPage.Products
            .Select(p => p.Id);

        Assert.Empty(firstIds.Intersect(secondIds));
    }

    [Fact]
    public async Task InvalidPriceRange_ShouldReturnValidationError()
    {
        await using var database =
            await TestDatabase.CreateAsync();

        var controller = new CatalogController(
            database.Context);

        var result = await controller.Index(
            search: null,
            categoryId: null,
            roomId: null,
            colorId: null,
            materialId: null,
            minPrice: 100m,
            maxPrice: 10m);

        var view = Assert.IsType<ViewResult>(result);

        var model = Assert.IsType<CatalogViewModel>(
            view.Model);

        Assert.False(controller.ModelState.IsValid);

        Assert.Empty(model.Products);

        Assert.Equal(0, model.TotalProducts);
    }


    [Fact]
    public async Task UnknownProduct_ShouldReturnEmptyResult()
    {
        await using var database =
            await TestDatabase.CreateAsync();

        var model = await GetCatalogAsync(
            database.Context,
            search: "unknown-product-123");

        Assert.Empty(model.Products);

        Assert.Equal(0, model.TotalProducts);
    }


    private static async Task<CatalogViewModel>
        GetCatalogAsync(
            ApplicationContext context,
            string? search = null,
            int? categoryId = null,
            int? roomId = null,
            int? colorId = null,
            int? materialId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            bool inStockOnly = false,
            string sortBy = "name",
            int page = 1)
    {
        var controller = new CatalogController(context);

        var result = await controller.Index(
            search,
            categoryId,
            roomId,
            colorId,
            materialId,
            minPrice,
            maxPrice,
            inStockOnly,
            sortBy,
            page);

        var view = Assert.IsType<ViewResult>(result);

        return Assert.IsType<CatalogViewModel>(
            view.Model);
    }
}