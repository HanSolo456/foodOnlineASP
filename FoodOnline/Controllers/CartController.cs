using FoodOnline.Data;
using FoodOnline.Infrastructure;
using FoodOnline.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodOnline.Controllers;

public class CartController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    private const string CartSessionKey = "FoodOnline.Cart";
    private const decimal DeliveryFee = 3.99m;

    public async Task<IActionResult> Index()
    {
        var viewModel = await BuildCartViewModelAsync();
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int id, int quantity = 1)
    {
        var menuItem = await context.MenuItems.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id && item.IsAvailable);
        if (menuItem is null)
        {
            return NotFound();
        }

        if (quantity < 1)
        {
            quantity = 1;
        }

        var cartLines = await GetCartLinesAsync();
        var existingLine = cartLines.FirstOrDefault(line => line.MenuItemId == id);
        if (existingLine is null)
        {
            cartLines.Add(new CartLine { MenuItemId = id, Quantity = quantity });
        }
        else
        {
            existingLine.Quantity += quantity;
        }

        SaveCartLines(cartLines);
        TempData["StatusMessage"] = $"{menuItem.Name} added to your cart.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, int quantity)
    {
        var cartLines = await GetCartLinesAsync();
        var existingLine = cartLines.FirstOrDefault(line => line.MenuItemId == id);
        if (existingLine is null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (quantity <= 0)
        {
            cartLines.Remove(existingLine);
        }
        else
        {
            existingLine.Quantity = quantity;
        }

        SaveCartLines(cartLines);
        TempData["StatusMessage"] = "Cart updated.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id)
    {
        var cartLines = await GetCartLinesAsync();
        var existingLine = cartLines.FirstOrDefault(line => line.MenuItemId == id);
        if (existingLine is not null)
        {
            cartLines.Remove(existingLine);
            SaveCartLines(cartLines);
            TempData["StatusMessage"] = "Item removed from cart.";
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Checkout()
    {
        var viewModel = await BuildCheckoutViewModelAsync();
        if (viewModel.Items.Count == 0)
        {
            TempData["StatusMessage"] = "Your cart is empty.";
            return RedirectToAction(nameof(Index));
        }

        return View(viewModel);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cartLines = await GetCartLinesAsync();
        if (cartLines.Count == 0)
        {
            TempData["StatusMessage"] = "Your cart is empty.";
            return RedirectToAction(nameof(Index));
        }

        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var viewModel = await BuildCheckoutViewModelAsync(model.SelectedAddressId, model.NewAddress, model.SaveNewAddress);

        Address? shippingAddress = null;
        if (model.SelectedAddressId.HasValue)
        {
            shippingAddress = await context.Addresses.AsNoTracking()
                .FirstOrDefaultAsync(address => address.Id == model.SelectedAddressId.Value && address.UserId == userId);
        }
        else if (IsNewAddressValid(model.NewAddress))
        {
            shippingAddress = new Address
            {
                UserId = userId,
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
        }

        if (shippingAddress is null)
        {
            ModelState.AddModelError(string.Empty, "Choose a saved address or fill out a new shipping address.");
            viewModel.NewAddress = model.NewAddress;
            viewModel.SelectedAddressId = model.SelectedAddressId;
            viewModel.SaveNewAddress = model.SaveNewAddress;
            return View(viewModel);
        }

        if (shippingAddress.Id == 0 && model.SaveNewAddress)
        {
            context.Addresses.Add(shippingAddress);
            await context.SaveChangesAsync();
        }

        var menuItemIds = cartLines.Select(line => line.MenuItemId).ToList();
        var menuItems = await context.MenuItems.AsNoTracking()
            .Where(item => menuItemIds.Contains(item.Id))
            .ToListAsync();

        var order = new Order
        {
            UserId = userId,
            PlacedAt = DateTimeOffset.UtcNow,
            Status = "Placed",
            PaymentStatus = "Completed",
            RecipientName = shippingAddress.RecipientName,
            ShippingLine1 = shippingAddress.Line1,
            ShippingLine2 = shippingAddress.Line2,
            ShippingCity = shippingAddress.City,
            ShippingState = shippingAddress.State,
            ShippingPostalCode = shippingAddress.PostalCode,
            ShippingCountry = shippingAddress.Country,
            Subtotal = menuItems.Sum(item => item.Price * cartLines.First(line => line.MenuItemId == item.Id).Quantity),
            DeliveryFee = DeliveryFee,
            TotalAmount = menuItems.Sum(item => item.Price * cartLines.First(line => line.MenuItemId == item.Id).Quantity) + DeliveryFee,
            PaymentMethod = "Mock payment",
            TransactionReference = $"MOCK-{Guid.NewGuid():N}"[..20]
        };

        foreach (var cartLine in cartLines)
        {
            var menuItem = menuItems.FirstOrDefault(item => item.Id == cartLine.MenuItemId);
            if (menuItem is null)
            {
                continue;
            }

            var lineTotal = menuItem.Price * cartLine.Quantity;
            order.Items.Add(new OrderItem
            {
                MenuItemId = menuItem.Id,
                MenuItemName = menuItem.Name,
                UnitPrice = menuItem.Price,
                Quantity = cartLine.Quantity,
                LineTotal = lineTotal
            });
        }

        order.PaymentTransactions.Add(new PaymentTransaction
        {
            PaymentMethod = "Mock payment",
            TransactionReference = order.TransactionReference ?? $"MOCK-{Guid.NewGuid():N}"[..20],
            Status = "Completed",
            Amount = order.TotalAmount,
            ProcessedAt = DateTimeOffset.UtcNow
        });

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        HttpContext.Session.Remove(CartSessionKey);
        TempData["StatusMessage"] = "Your order was placed successfully.";

        return RedirectToAction("Details", "Orders", new { id = order.Id });
    }

    private async Task<CartIndexViewModel> BuildCartViewModelAsync()
    {
        var cartLines = await GetCartLinesAsync();
        var menuItemIds = cartLines.Select(line => line.MenuItemId).ToList();
        var menuItems = await context.MenuItems.AsNoTracking()
            .Where(item => menuItemIds.Contains(item.Id))
            .ToListAsync();

        var items = new List<CartItemViewModel>();
        foreach (var cartLine in cartLines)
        {
            var menuItem = menuItems.FirstOrDefault(item => item.Id == cartLine.MenuItemId);
            if (menuItem is null)
            {
                continue;
            }

            items.Add(new CartItemViewModel
            {
                MenuItemId = menuItem.Id,
                Name = menuItem.Name,
                Category = menuItem.Category,
                ImageUrl = menuItem.ImageUrl,
                UnitPrice = menuItem.Price,
                Quantity = cartLine.Quantity,
                LineTotal = menuItem.Price * cartLine.Quantity
            });
        }

        return new CartIndexViewModel
        {
            Items = items,
            Subtotal = items.Sum(item => item.LineTotal),
            DeliveryFee = items.Count == 0 ? 0 : DeliveryFee
        };
    }

    private async Task<CheckoutViewModel> BuildCheckoutViewModelAsync(int? selectedAddressId = null, AddressInputViewModel? newAddress = null, bool saveNewAddress = true)
    {
        var cartLines = await GetCartLinesAsync();
        var menuItemIds = cartLines.Select(line => line.MenuItemId).ToList();
        var menuItems = await context.MenuItems.AsNoTracking()
            .Where(item => menuItemIds.Contains(item.Id))
            .ToListAsync();

        var items = new List<CartItemViewModel>();
        foreach (var cartLine in cartLines)
        {
            var menuItem = menuItems.FirstOrDefault(item => item.Id == cartLine.MenuItemId);
            if (menuItem is null)
            {
                continue;
            }

            items.Add(new CartItemViewModel
            {
                MenuItemId = menuItem.Id,
                Name = menuItem.Name,
                Category = menuItem.Category,
                ImageUrl = menuItem.ImageUrl,
                UnitPrice = menuItem.Price,
                Quantity = cartLine.Quantity,
                LineTotal = menuItem.Price * cartLine.Quantity
            });
        }

        var userId = userManager.GetUserId(User);
        var savedAddresses = userId is null
            ? []
            : await context.Addresses.AsNoTracking()
                .Where(address => address.UserId == userId)
                .OrderByDescending(address => address.IsDefault)
                .ThenBy(address => address.Label)
                .ToListAsync();

        return new CheckoutViewModel
        {
            SelectedAddressId = selectedAddressId ?? savedAddresses.FirstOrDefault()?.Id,
            NewAddress = newAddress ?? new AddressInputViewModel { Country = "USA" },
            SaveNewAddress = saveNewAddress,
            SavedAddresses = savedAddresses,
            Items = items,
            Subtotal = items.Sum(item => item.LineTotal),
            DeliveryFee = items.Count == 0 ? 0 : DeliveryFee
        };
    }

    private async Task<List<CartLine>> GetCartLinesAsync()
    {
        await Task.Yield();
        return HttpContext.Session.GetJson<List<CartLine>>(CartSessionKey) ?? [];
    }

    private void SaveCartLines(List<CartLine> cartLines)
    {
        HttpContext.Session.SetJson(CartSessionKey, cartLines);
    }

    private static bool IsNewAddressValid(AddressInputViewModel address)
    {
        return !string.IsNullOrWhiteSpace(address.Label)
            && !string.IsNullOrWhiteSpace(address.RecipientName)
            && !string.IsNullOrWhiteSpace(address.Line1)
            && !string.IsNullOrWhiteSpace(address.City)
            && !string.IsNullOrWhiteSpace(address.State)
            && !string.IsNullOrWhiteSpace(address.PostalCode)
            && !string.IsNullOrWhiteSpace(address.Country);
    }
}