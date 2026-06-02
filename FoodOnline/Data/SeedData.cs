using FoodOnline.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodOnline.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();

        if (await context.MenuItems.AnyAsync())
        {
            return;
        }

        context.MenuItems.AddRange(
            new MenuItem
            {
                Name = "Margherita Pizza",
                Category = "Pizza",
                Description = "Fresh basil, tomato sauce, mozzarella, and olive oil.",
                Price = 12.99m,
                ImageUrl = "https://images.unsplash.com/photo-1513104890138-7c749659a591?auto=format&fit=crop&w=900&q=80",
                IsAvailable = true
            },
            new MenuItem
            {
                Name = "Chicken Burger",
                Category = "Burgers",
                Description = "Crispy chicken, lettuce, tomato, and special sauce.",
                Price = 10.49m,
                ImageUrl = "https://images.unsplash.com/photo-1568901346375-23c9450c58cd?auto=format&fit=crop&w=900&q=80",
                IsAvailable = true
            },
            new MenuItem
            {
                Name = "Paneer Bowl",
                Category = "Bowls",
                Description = "Paneer, rice, roasted vegetables, and herb dressing.",
                Price = 11.25m,
                ImageUrl = "https://images.unsplash.com/photo-1547592180-85f173990554?auto=format&fit=crop&w=900&q=80",
                IsAvailable = true
            },
            new MenuItem
            {
                Name = "Pasta Alfredo",
                Category = "Pasta",
                Description = "Creamy garlic alfredo with parmesan and parsley.",
                Price = 13.50m,
                ImageUrl = "https://images.unsplash.com/photo-1621996346565-e3dbc646d9a9?auto=format&fit=crop&w=900&q=80",
                IsAvailable = true
            },
            new MenuItem
            {
                Name = "Chocolate Shake",
                Category = "Drinks",
                Description = "Rich chocolate milkshake topped with whipped cream.",
                Price = 4.95m,
                ImageUrl = "https://images.unsplash.com/photo-1572490122747-3968b75cc699?auto=format&fit=crop&w=900&q=80",
                IsAvailable = true
            },
            new MenuItem
            {
                Name = "Caesar Salad",
                Category = "Salads",
                Description = "Crisp romaine, parmesan, croutons, and Caesar dressing.",
                Price = 9.75m,
                ImageUrl = "https://images.unsplash.com/photo-1512852939750-1305098529bf?auto=format&fit=crop&w=900&q=80",
                IsAvailable = true
            });

        await context.SaveChangesAsync();
    }
}