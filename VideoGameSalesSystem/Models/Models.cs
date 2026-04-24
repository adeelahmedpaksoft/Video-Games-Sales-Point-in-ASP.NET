// =============================================
// Models Layer - Domain Classes
// CNIT 450 - Video Game Sales System
// =============================================

namespace VideoGameSalesSystem.Models
{
    // ─── User / Role ───────────────────────────────────────────────
    public class Role
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; } = string.Empty;
    }

    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int RoleID { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }

        // Helper properties
        public bool IsAdmin => RoleName == "Administrator";
        public bool IsManager => RoleName == "StoreManager";
        public bool IsCustomer => RoleName == "Customer";
    }

    // ─── Product / Category ───────────────────────────────────────
    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class Product
    {
        public int ProductID { get; set; }
        public string Title { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string Platform { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAt { get; set; }

        public bool IsLowStock => StockQuantity <= 10;
        public string DisplayPrice => Price.ToString("C");
    }

    // ─── Order / OrderItem ────────────────────────────────────────
    public class Order
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public string Notes { get; set; } = string.Empty;
        public List<OrderItem> Items { get; set; } = new();
        public int ItemCount { get; set; }
    }

    public class OrderItem
    {
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public string ProductTitle { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal => Quantity * UnitPrice;
    }

    // ─── Transaction ──────────────────────────────────────────────
    public class Transaction
    {
        public int TransactionID { get; set; }
        public int OrderID { get; set; }
        public string PaymentMethod { get; set; } = "Credit Card";
        public string PaymentStatus { get; set; } = "Completed";
        public DateTime TransactionDate { get; set; }
        public decimal AmountPaid { get; set; }
        public string CustomerName { get; set; } = string.Empty;
    }

    // ─── Reports ──────────────────────────────────────────────────
    public class SalesReportItem
    {
        public string ProductTitle { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int TotalSold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class CustomerReportItem
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ItemCount { get; set; }
    }

    // ─── Cart (in-memory) ─────────────────────────────────────────
    public class CartItem
    {
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; } = 1;
        public decimal Subtotal => Product.Price * Quantity;
    }

    // ─── Session (current logged-in user) ─────────────────────────
    public static class Session
    {
        public static User? CurrentUser { get; set; }
        public static bool IsLoggedIn => CurrentUser != null;
        public static List<CartItem> Cart { get; set; } = new();

        public static void Logout()
        {
            CurrentUser = null;
            Cart.Clear();
        }
    }
}
