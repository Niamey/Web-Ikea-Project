using IkeaWeb.ViewModels.Catalog;
using Xunit;

namespace IkeaWeb.Tests.Unit;

public class PaginationTests
{
    [Theory]
    [InlineData(0, 1, 1, false, false)]
    [InlineData(8, 1, 1, false, false)]
    [InlineData(16, 1, 2, false, true)]
    [InlineData(16, 2, 2, true, false)]
    [InlineData(17, 2, 3, true, true)]
    public void Pagination_ShouldCalculateCorrectly(
        int totalProducts,
        int page,
        int expectedPages,
        bool expectedPrevious,
        bool expectedNext)
    {
        var model = new CatalogViewModel
        {
            TotalProducts = totalProducts,
            PageSize = 8,
            Page = page
        };

        Assert.Equal(expectedPages, model.TotalPages);

        Assert.Equal(
            expectedPrevious,
            model.HasPreviousPage);

        Assert.Equal(
            expectedNext,
            model.HasNextPage);
    }
}