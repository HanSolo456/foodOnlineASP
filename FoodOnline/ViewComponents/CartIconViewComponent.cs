using FoodOnline.Infrastructure;
using FoodOnline.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodOnline.ViewComponents;

/// <summary>
/// Renders the cart icon in the navbar with a live item-count badge.
/// Reads directly from session so every page always shows the correct count.
/// </summary>
public class CartIconViewComponent : ViewComponent
{
    private const string CartSessionKey = "FoodOnline.Cart";

    public IViewComponentResult Invoke()
    {
        // ViewComponent has HttpContext available through its context
        var cartLines = HttpContext.Session.GetJson<List<CartLine>>(CartSessionKey) ?? [];
        int itemCount = cartLines.Count;
        return View(itemCount);
    }
}
