using FoodOnline.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodOnline.Controllers;

[Authorize]
public class OrdersController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var orders = await context.Orders.AsNoTracking()
            .Include(order => order.Items)
            .Include(order => order.PaymentTransactions)
            .Where(order => order.UserId == userId)
            .OrderByDescending(order => order.Id)
            .ToListAsync();

        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var order = await context.Orders.AsNoTracking()
            .Include(currentOrder => currentOrder.Items)
            .Include(currentOrder => currentOrder.PaymentTransactions)
            .FirstOrDefaultAsync(currentOrder => currentOrder.Id == id && currentOrder.UserId == userId);

        if (order is null)
        {
            return NotFound();
        }

        return View(order);
    }
}