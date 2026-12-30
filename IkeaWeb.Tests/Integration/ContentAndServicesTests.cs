using IkeaWeb.Controllers;
using IkeaWeb.Services;
using IkeaWeb.Tests.Helpers;
using IkeaWeb.ViewModels.Collections;
using IkeaWeb.ViewModels.Content;
using IkeaWeb.ViewModels.Stores;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace IkeaWeb.Tests.Integration;

public class ContentAndServicesTests
{

    [Fact]
    public async Task Collection_ShouldContainCorrectProducts()
    {
        await using var database =
            await TestDatabase.CreateAsync();

        var context = database.Context;

        var collection = await context.Collections
            .SingleAsync(c =>
                c.Slug == "cozy-bedroom");

        var controller =
            new CollectionsController(context);

        var result = await controller.Details(
            collection.Id);

        var view = Assert.IsType<ViewResult>(result);

        var model =
            Assert.IsType<CollectionDetailsViewModel>(
                view.Model);

        Assert.Equal(
            "Затишна спальня",
            model.Collection.Name);

        Assert.Equal(4, model.Products.Count);

        Assert.Contains(model.Products, product =>
            product.ArticleNumber == "IW-0001");
    }

    [Fact]
    public async Task UnpublishedAndFutureArticles_ShouldBeHidden()
    {
        await using var database =
            await TestDatabase.CreateAsync();

        var context = database.Context;

        var unpublished = await context.Articles
            .SingleAsync(a =>
                a.Slug == "cozy-bedroom");

        var future = await context.Articles
            .SingleAsync(a =>
                a.Slug == "small-living-room");

        unpublished.IsPublished = false;

        future.PublishedAt =
            DateTime.UtcNow.AddDays(10);

        await context.SaveChangesAsync();

        var controller = new ContentController(context);

        var result = await controller.Ideas();

        var view = Assert.IsType<ViewResult>(result);

        var model =
            Assert.IsType<ContentIndexViewModel>(
                view.Model);

        Assert.Empty(model.Articles);

        var unpublishedResult =
            await controller.Details(
                unpublished.Slug);

        var futureResult =
            await controller.Details(
                future.Slug);

        Assert.IsType<NotFoundResult>(
            unpublishedResult);

        Assert.IsType<NotFoundResult>(
            futureResult);
    }


    [Fact]
    public async Task HomeService_ShouldReturnCatalogData()
    {
        await using var database =
            await TestDatabase.CreateAsync();

        var service =
            new HomeCatalogService(database.Context);

        var model = await service.GetHomeDataAsync();

        Assert.Equal(3, model.Banners.Count);

        Assert.Equal(6, model.FeaturedProducts.Count);

        Assert.Equal(8, model.PopularProducts.Count);

        Assert.Equal(8, model.NewProducts.Count);

        Assert.Equal(6, model.DiscountedProducts.Count);

        Assert.Equal(8, model.Categories.Count);

        Assert.Equal(8, model.Rooms.Count);

        Assert.Equal(3, model.FeaturedCollections.Count);

        Assert.Equal(4, model.NewCollections.Count);

        Assert.Equal(4, model.Articles.Count);

        Assert.All(
            model.FeaturedProducts,
            product => Assert.True(product.IsFeatured));

        Assert.All(
            model.DiscountedProducts,
            product => Assert.True(product.HasDiscount));
    }


    [Fact]
    public async Task StoreSearch_ShouldReturnCorrectCity()
    {
        await using var database =
            await TestDatabase.CreateAsync();

        var service =
            new StoreSelectionService(database.Context);

        var stores = await service.GetStoresAsync("Київ");

        var store = Assert.Single(stores);

        Assert.Equal("Київ", store.City);
    }


    [Fact]
    public async Task StoreSelection_ShouldCreateCookie()
    {
        await using var database =
            await TestDatabase.CreateAsync();

        var service =
            new StoreSelectionService(database.Context);

        var stores = await service.GetStoresAsync("Львів");

        var store = Assert.Single(stores);

        var httpContext = new DefaultHttpContext();

        httpContext.Request.Scheme = "https";

        var success = await service.SelectStoreAsync(
            httpContext,
            store.Id);

        Assert.True(success);

        var cookie =
            httpContext.Response.Headers["Set-Cookie"]
                .ToString();

        Assert.Contains(
            $"IkeaWeb.SelectedStore={store.Id}",
            cookie);

        var nextRequest = new DefaultHttpContext();

        nextRequest.Request.Scheme = "https";

        nextRequest.Request.Headers["Cookie"] =
            $"IkeaWeb.SelectedStore={store.Id}";

        var selectedStore =
            await service.GetSelectedStoreAsync(
                nextRequest);

        var selected =
            Assert.IsType<StoreViewModel>(
                selectedStore);

        Assert.Equal("Львів", selected.City);

        Assert.Equal(store.Id, selected.Id);
    }


    [Fact]
    public async Task ShortSearchQuery_ShouldReturnNoSuggestions()
    {
        await using var database =
            await TestDatabase.CreateAsync();

        var controller =
            new SearchController(database.Context);

        var result = await controller.Suggestions(
            "a",
            CancellationToken.None);

        var json = Assert.IsType<JsonResult>(result);

        var products =
            Assert.IsType<object[]>(json.Value);

        Assert.Empty(products);
    }
}