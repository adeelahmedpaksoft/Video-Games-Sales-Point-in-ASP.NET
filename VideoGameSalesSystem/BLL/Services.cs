// =============================================
// BLL - Business Logic Layer
// =============================================
using System.Security.Cryptography;
using System.Text;
using VideoGameSalesSystem.DAL;
using VideoGameSalesSystem.Models;

namespace VideoGameSalesSystem.BLL
{
    // ─── Auth Service ─────────────────────────────────────────────
    public class AuthService
    {
        private readonly UserDAL _dal = new();

        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }

        public User? Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;
            var hash = HashPassword(password);
            return _dal.GetUserByCredentials(username.Trim(), hash);
        }

        public (bool success, string message) Register(string username, string password, string fullName, string email)
        {
            if (string.IsNullOrWhiteSpace(username)) return (false, "Username is required.");
            if (username.Length < 3) return (false, "Username must be at least 3 characters.");
            if (string.IsNullOrWhiteSpace(password)) return (false, "Password is required.");
            if (password.Length < 3) return (false, "Password must be at least 3 characters.");
            if (string.IsNullOrWhiteSpace(fullName)) return (false, "Full name is required.");
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) return (false, "Valid email is required.");
            if (_dal.UsernameExists(username.Trim())) return (false, "Username already taken.");
            if (_dal.EmailExists(email.Trim())) return (false, "Email already registered.");

            var user = new User
            {
                Username = username.Trim(),
                PasswordHash = HashPassword(password),
                FullName = fullName.Trim(),
                Email = email.Trim()
            };
            return _dal.RegisterUser(user) ? (true, "Account created!") : (false, "Registration failed.");
        }
    }

    // ─── Product Service ──────────────────────────────────────────
    public class ProductService
    {
        private readonly ProductDAL _dal = new();

        public List<Product> GetAvailableProducts() => _dal.GetAvailableProducts();
        public List<Product> GetAllProducts() => _dal.GetAllProducts();
        public List<Product> SearchProducts(string kw, int catID = 0) => _dal.SearchProducts(kw, catID);
        public List<Product> GetLowStockProducts() => _dal.GetLowStockProducts();
        public List<Category> GetCategories() => _dal.GetCategories();
        public Product? GetProduct(int id) => _dal.GetProductByID(id);

        public (bool ok, string msg) AddProduct(Product p)
        {
            if (string.IsNullOrWhiteSpace(p.Title)) return (false, "Title required.");
            if (p.Price <= 0) return (false, "Price must be > 0.");
            if (p.StockQuantity < 0) return (false, "Stock cannot be negative.");
            return _dal.AddProduct(p) ? (true, "Product added!") : (false, "Failed to add product.");
        }

        public (bool ok, string msg) UpdateProduct(Product p)
        {
            if (string.IsNullOrWhiteSpace(p.Title)) return (false, "Title required.");
            if (p.Price <= 0) return (false, "Price must be > 0.");
            return _dal.UpdateProduct(p) ? (true, "Product updated!") : (false, "Failed to update.");
        }

        public bool DeleteProduct(int id) => _dal.DeleteProduct(id);
        public bool AddCategory(string name, string desc) => _dal.AddCategory(name, desc);
    }

    // ─── Order Service ────────────────────────────────────────────
    public class OrderService
    {
        private readonly OrderDAL _dal = new();

        public (bool ok, int orderID) PlaceOrder(int customerID, List<CartItem> cart)
        {
            if (cart.Count == 0) return (false, -1);
            var orderID = _dal.CreateOrder(customerID, cart);
            return orderID > 0 ? (true, orderID) : (false, -1);
        }

        public List<Order> GetAllOrders() => _dal.GetAllOrders();
        public List<Order> GetMyOrders(int customerID) => _dal.GetOrdersByCustomer(customerID);
        public List<OrderItem> GetOrderItems(int orderID) => _dal.GetOrderItems(orderID);
        public bool UpdateStatus(int orderID, string status) => _dal.UpdateOrderStatus(orderID, status);
    }

    // ─── Report Service ───────────────────────────────────────────
    public class ReportService
    {
        private readonly ReportDAL _dal = new();

        public List<SalesReportItem> GetSalesReport() => _dal.GetProductSalesReport();
        public List<CustomerReportItem> GetCustomerHistory(int custID) => _dal.GetCustomerPurchaseHistory(custID);
        public (decimal revenue, int orders, int products) GetDashboardStats() => _dal.GetDashboardStats();

        public string GenerateCsvSalesReport(List<SalesReportItem> items)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Product Title,Category,Platform,Price,Stock,Units Sold,Revenue");
            foreach (var i in items)
                sb.AppendLine($"\"{i.ProductTitle}\",\"{i.CategoryName}\",\"{i.Platform}\",{i.Price},{i.StockQuantity},{i.TotalSold},{i.TotalRevenue}");
            return sb.ToString();
        }
    }
}
