using FoodOnline.Data;
using FoodOnline.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodOnline.Controllers;

public class MenuController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(string? searchTerm, string? category)
    {
        var query = context.MenuItems.AsNoTracking().Where(item => item.IsAvailable);

        var categories = await context.MenuItems.AsNoTracking()
            .Where(item => item.IsAvailable)
            .Select(item => item.Category)
            .Distinct()
            .OrderBy(categoryName => categoryName)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(item => item.Name.Contains(searchTerm) || item.Description.Contains(searchTerm));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(item => item.Category == category);
        }

        var menuItems = await query.OrderBy(item => item.Category).ThenBy(item => item.Name).ToListAsync();

        return View(new MenuIndexViewModel
        {
            SearchTerm = searchTerm,
            Category = category,
            Categories = categories,
            MenuItems = menuItems
        });
    }
}