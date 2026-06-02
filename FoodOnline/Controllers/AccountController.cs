using FoodOnline.Data;
using FoodOnline.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodOnline.Controllers;

[Authorize]
public class AccountController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var viewModel = await BuildAccountViewModelAsync();
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAddress(AccountDetailsViewModel model)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            return View("Index", await BuildAccountViewModelAsync(model.NewAddress));
        }

        var address = new Address
        {
            UserId = user.Id,
            Label = model.NewAddress.Label,
            RecipientName = model.NewAddress.RecipientName,
            Line1 = model.NewAddress.Line1,
            Line2 = model.NewAddress.Line2,
            City = model.NewAddress.City,
            State = model.NewAddress.State,
            PostalCode = model.NewAddress.PostalCode,
            Country = model.NewAddress.Country,
            IsDefault = model.NewAddress.IsDefault
        };

        if (address.IsDefault)
        {
            var currentDefaults = await context.Addresses.Where(existing => existing.UserId == user.Id && existing.IsDefault).ToListAsync();
            foreach (var currentDefault in currentDefaults)
            {
                currentDefault.IsDefault = false;
            }
        }

        context.Addresses.Add(address);
        await context.SaveChangesAsync();

        TempData["StatusMessage"] = "Address saved.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<AccountDetailsViewModel> BuildAccountViewModelAsync(AddressInputViewModel? newAddress = null)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return new AccountDetailsViewModel();
        }

        var addresses = await context.Addresses.AsNoTracking()
            .Where(address => address.UserId == user.Id)
            .OrderByDescending(address => address.IsDefault)
            .ThenBy(address => address.Label)
            .ToListAsync();

        var recentOrders = await context.Orders.AsNoTracking()
            .Where(order => order.UserId == user.Id)
            .OrderByDescending(order => order.Id)
            .Take(5)
            .ToListAsync();

        return new AccountDetailsViewModel
        {
            UserName = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            Addresses = addresses,
            RecentOrders = recentOrders,
            NewAddress = newAddress ?? new AddressInputViewModel { Country = "USA" }
        };
    }
}