using IkeaWeb.ViewModels.Catalog;
using Xunit;

namespace IkeaWeb.Tests.Unit;

public class ProductCardTests
{
    [Theory]
    [InlineData(414, 499, true, 17)]
    [InlineData(30, 39, true, 23)]
    [InlineData(20, 20, false, 0)]
    [InlineData(20, 10, false, 0)]
    public void Discount_ShouldBeCalculatedCorrectly(
        int price,
        int oldPrice,
        bool hasDiscount,
        int expectedPercentage)
    {

        var product = new ProductCardViewModel
        {
            Price = price,
            OldPrice = oldPrice
        };


        var actualPercentage = product.DiscountPercentage;


        Assert.Equal(hasDiscount, product.HasDiscount);

        Assert.Equal(
            expectedPercentage,
            actualPercentage);
    }

    [Fact]
    public void Product_WithoutOldPrice_HasNoDiscount()
    {
        var product = new ProductCardViewModel
        {
            Price = 100m,
            OldPrice = null
        };

        Assert.False(product.HasDiscount);

        Assert.Equal(0, product.DiscountPercentage);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(45, true)]
    public void InStock_ShouldDependOnStockQuantity(
        int quantity,
        bool expected)
    {
        var product = new ProductCardViewModel
        {
            StockQuantity = quantity
        };

        Assert.Equal(expected, product.InStock);
    }
}