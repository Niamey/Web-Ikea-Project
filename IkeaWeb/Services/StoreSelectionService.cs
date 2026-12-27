using IkeaWeb.Data;
using IkeaWeb.ViewModels.Stores;
using Microsoft.EntityFrameworkCore;

namespace IkeaWeb.Services;

public class StoreSelectionService
{
    private const string CookieName =
        "IkeaWeb.SelectedStore";

    private readonly ApplicationContext _context;

    public StoreSelectionService(ApplicationContext context)
    {
        _context = context;
    }


    public async Task<List<StoreViewModel>> GetStoresAsync(
        string? search,
        CancellationToken cancellationToken = default)
    {
        var query = GetActiveStores();

        search = search?.Trim();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(s =>
                s.Name.Contains(search) ||
                s.City.Contains(search) ||
                (s.Address != null &&
                 s.Address.Contains(search)));
        }

        return await query
            .OrderBy(s => s.City)
            .ThenBy(s => s.Name)
            .ThenBy(s => s.Id)
            .ToListAsync(cancellationToken);
    }


    public async Task<StoreViewModel?> GetStoreAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await GetActiveStores()
            .FirstOrDefaultAsync(
                s => s.Id == id,
                cancellationToken);
    }

    public async Task<StoreViewModel?> GetSelectedStoreAsync(
        HttpContext httpContext,
        CancellationToken cancellationToken = default)
    {
        var cookie = httpContext.Request
            .Cookies[CookieName];

        if (!int.TryParse(cookie, out int storeId))
        {
            return null;
        }

        return await GetStoreAsync(
            storeId,
            cancellationToken);
    }


    public async Task<bool> SelectStoreAsync(
        HttpContext httpContext,
        int storeId,
        CancellationToken cancellationToken = default)
    {
        var exists = await _context.Stores
            .AnyAsync(
                s => s.Id == storeId && s.IsActive,
                cancellationToken);

        if (!exists)
        {
            return false;
        }

        httpContext.Response.Cookies.Append(
            CookieName,
            storeId.ToString(),
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                Path = "/"
            });

        return true;
    }


    public void ClearSelectedStore(
        HttpContext httpContext)
    {
        httpContext.Response.Cookies.Delete(
            CookieName,
            new CookieOptions
            {
                Path = "/",
                Secure = true,
                HttpOnly = true,
                SameSite = SameSiteMode.Lax
            });
    }


    private IQueryable<StoreViewModel> GetActiveStores()
    {
        return _context.Stores
            .AsNoTracking()
            .Where(s => s.IsActive)
            .Select(s => new StoreViewModel
            {
                Id = s.Id,
                Name = s.Name,
                City = s.City,
                Address = s.Address,
                PostalCode = s.PostalCode,

                ImageUrl = s.ImageUrl
                    ?? "/images/placeholder.svg",

                OpeningTime = s.OpeningTime,
                ClosingTime = s.ClosingTime
            });
    }
}