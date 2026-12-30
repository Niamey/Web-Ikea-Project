using IkeaWeb.Services;
using IkeaWeb.ViewModels.Stores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IkeaWeb.Controllers;

[AllowAnonymous]
public class StoresController : Controller
{
    private readonly StoreSelectionService _storeService;

    public StoresController(
        StoreSelectionService storeService)
    {
        _storeService = storeService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        CancellationToken cancellationToken)
    {
        search = search?.Trim();

        if (search?.Length > 100)
        {
            return BadRequest();
        }

        var model = new StoresIndexViewModel
        {
            Search = search,

            Stores = await _storeService.GetStoresAsync(
                search,
                cancellationToken),

            SelectedStore =
                await _storeService.GetSelectedStoreAsync(
                    HttpContext,
                    cancellationToken)
        };

        return View(model);
    }


    [HttpGet]
    public async Task<IActionResult> Details(
        int id,
        CancellationToken cancellationToken)
    {
        var store = await _storeService.GetStoreAsync(
            id,
            cancellationToken);

        if (store == null)
        {
            return NotFound();
        }

        return View(store);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SelectStore(
        int id,
        CancellationToken cancellationToken)
    {
        var selected = await _storeService.SelectStoreAsync(
            HttpContext,
            id,
            cancellationToken);

        if (!selected)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ClearSelection()
    {
        _storeService.ClearSelectedStore(HttpContext);

        return RedirectToAction(nameof(Index));
    }
}