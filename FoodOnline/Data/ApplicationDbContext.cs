using FoodOnline.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FoodOnline.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
	public DbSet<MenuItem> MenuItems => Set<MenuItem>();

	public DbSet<Address> Addresses => Set<Address>();

	public DbSet<Order> Orders => Set<Order>();

	public DbSet<OrderItem> OrderItems => Set<OrderItem>();

	public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
}
