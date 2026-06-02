using System.ComponentModel.DataAnnotations;

namespace FoodOnline.Models;

public class MenuItem
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "99999.99")]
    public decimal Price { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsAvailable { get; set; } = true;
}

public class CartLine
{
    public int MenuItemId { get; set; }

    public int Quantity { get; set; }
}

public class Address
{
    public int Id { get; set; }

    [Required]
    [StringLength(64)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Label { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string RecipientName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Line1 { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Line2 { get; set; }

    [Required]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string State { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string PostalCode { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Country { get; set; } = "USA";

    public bool IsDefault { get; set; }
}

public class Order
{
    public int Id { get; set; }

    [Required]
    [StringLength(64)]
    public string UserId { get; set; } = string.Empty;

    public DateTimeOffset PlacedAt { get; set; }

    [Required]
    [StringLength(40)]
    public string Status { get; set; } = "Placed";

    [Required]
    [StringLength(40)]
    public string PaymentStatus { get; set; } = "Pending";

    [Required]
    [StringLength(120)]
    public string RecipientName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string ShippingLine1 { get; set; } = string.Empty;

    [StringLength(200)]
    public string? ShippingLine2 { get; set; }

    [Required]
    [StringLength(100)]
    public string ShippingCity { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ShippingState { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string ShippingPostalCode { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string ShippingCountry { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.00", "999999.99")]
    public decimal Subtotal { get; set; }

    [Range(typeof(decimal), "0.00", "999999.99")]
    public decimal DeliveryFee { get; set; }

    [Range(typeof(decimal), "0.00", "999999.99")]
    public decimal TotalAmount { get; set; }

    [StringLength(40)]
    public string PaymentMethod { get; set; } = "Mock payment";

    [StringLength(80)]
    public string? TransactionReference { get; set; }

    public ICollection<OrderItem> Items { get; set; } = [];

    public ICollection<PaymentTransaction> PaymentTransactions { get; set; } = [];
}

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int MenuItemId { get; set; }

    [Required]
    [StringLength(120)]
    public string MenuItemName { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.00", "99999.99")]
    public decimal UnitPrice { get; set; }

    [Range(1, 999)]
    public int Quantity { get; set; }

    [Range(typeof(decimal), "0.00", "999999.99")]
    public decimal LineTotal { get; set; }
}

public class PaymentTransaction
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    [Required]
    [StringLength(40)]
    public string PaymentMethod { get; set; } = "Mock payment";

    [Required]
    [StringLength(80)]
    public string TransactionReference { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    public string Status { get; set; } = "Completed";

    [Range(typeof(decimal), "0.00", "999999.99")]
    public decimal Amount { get; set; }

    public DateTimeOffset ProcessedAt { get; set; }
}

public class AddressInputViewModel
{
    [Required]
    [StringLength(80)]
    public string Label { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string RecipientName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Line1 { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Line2 { get; set; }

    [Required]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string State { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string PostalCode { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Country { get; set; } = "USA";

    public bool IsDefault { get; set; }
}

public class MenuIndexViewModel
{
    public string? SearchTerm { get; set; }

    public string? Category { get; set; }

    public List<string> Categories { get; set; } = [];

    public List<MenuItem> MenuItems { get; set; } = [];
}

public class CartItemViewModel
{
    public int MenuItemId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal LineTotal { get; set; }
}

public class CartIndexViewModel
{
    public List<CartItemViewModel> Items { get; set; } = [];

    public decimal Subtotal { get; set; }

    public decimal DeliveryFee { get; set; }

    public decimal Total => Subtotal + DeliveryFee;
}

public class CheckoutViewModel
{
    public int? SelectedAddressId { get; set; }

    public AddressInputViewModel NewAddress { get; set; } = new();

    public bool SaveNewAddress { get; set; } = true;

    public List<Address> SavedAddresses { get; set; } = [];

    public List<CartItemViewModel> Items { get; set; } = [];

    public decimal Subtotal { get; set; }

    public decimal DeliveryFee { get; set; }

    public decimal Total => Subtotal + DeliveryFee;
}

public class AccountDetailsViewModel
{
    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public List<Address> Addresses { get; set; } = [];

    public List<Order> RecentOrders { get; set; } = [];

    public AddressInputViewModel NewAddress { get; set; } = new();
}