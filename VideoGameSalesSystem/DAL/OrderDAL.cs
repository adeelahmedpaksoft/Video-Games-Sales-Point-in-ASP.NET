// =============================================
// DAL - Order Data Access Layer
// =============================================
using Microsoft.Data.SqlClient;
using VideoGameSalesSystem.Models;

namespace VideoGameSalesSystem.DAL
{
    public class OrderDAL
    {
        public int CreateOrder(int customerID, List<CartItem> cartItems)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                decimal total = cartItems.Sum(i => i.Subtotal);

                // Insert Order
                var cmd = new SqlCommand(@"
                    INSERT INTO Orders (CustomerID, TotalAmount, Status)
                    OUTPUT INSERTED.OrderID
                    VALUES (@CustID, @Total, 'Completed')", conn, tran);
                cmd.Parameters.AddWithValue("@CustID", customerID);
                cmd.Parameters.AddWithValue("@Total", total);
                int orderID = (int)cmd.ExecuteScalar()!;

                // Insert Order Items & reduce stock
                foreach (var item in cartItems)
                {
                    var itemCmd = new SqlCommand(@"
                        INSERT INTO OrderItems (OrderID, ProductID, Quantity, UnitPrice)
                        VALUES (@OID, @PID, @Qty, @Price)", conn, tran);
                    itemCmd.Parameters.AddWithValue("@OID", orderID);
                    itemCmd.Parameters.AddWithValue("@PID", item.Product.ProductID);
                    itemCmd.Parameters.AddWithValue("@Qty", item.Quantity);
                    itemCmd.Parameters.AddWithValue("@Price", item.Product.Price);
                    itemCmd.ExecuteNonQuery();

                    var stockCmd = new SqlCommand("UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductID = @PID", conn, tran);
                    stockCmd.Parameters.AddWithValue("@Qty", item.Quantity);
                    stockCmd.Parameters.AddWithValue("@PID", item.Product.ProductID);
                    stockCmd.ExecuteNonQuery();
                }

                // Insert Transaction
                var tranCmd = new SqlCommand(@"
                    INSERT INTO Transactions (OrderID, PaymentMethod, AmountPaid)
                    VALUES (@OID, 'Credit Card', @Amount)", conn, tran);
                tranCmd.Parameters.AddWithValue("@OID", orderID);
                tranCmd.Parameters.AddWithValue("@Amount", total);
                tranCmd.ExecuteNonQuery();

                tran.Commit();
                return orderID;
            }
            catch
            {
                tran.Rollback();
                return -1;
            }
        }

        public List<Order> GetAllOrders()
        {
            var list = new List<Order>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(@"
                SELECT o.OrderID, o.CustomerID, u.FullName, u.Email,
                       o.OrderDate, o.TotalAmount, o.Status, ISNULL(o.Notes,''),
                       COUNT(oi.OrderItemID) AS ItemCount
                FROM Orders o
                JOIN Users u ON o.CustomerID = u.UserID
                LEFT JOIN OrderItems oi ON o.OrderID = oi.OrderID
                GROUP BY o.OrderID, o.CustomerID, u.FullName, u.Email,
                         o.OrderDate, o.TotalAmount, o.Status, o.Notes
                ORDER BY o.OrderDate DESC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapOrder(r));
            return list;
        }

        public List<Order> GetOrdersByCustomer(int customerID)
        {
            var list = new List<Order>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(@"
                SELECT o.OrderID, o.CustomerID, u.FullName, u.Email,
                       o.OrderDate, o.TotalAmount, o.Status, ISNULL(o.Notes,''),
                       COUNT(oi.OrderItemID) AS ItemCount
                FROM Orders o
                JOIN Users u ON o.CustomerID = u.UserID
                LEFT JOIN OrderItems oi ON o.OrderID = oi.OrderID
                WHERE o.CustomerID = @CustID
                GROUP BY o.OrderID, o.CustomerID, u.FullName, u.Email,
                         o.OrderDate, o.TotalAmount, o.Status, o.Notes
                ORDER BY o.OrderDate DESC", conn);
            cmd.Parameters.AddWithValue("@CustID", customerID);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapOrder(r));
            return list;
        }

        public List<OrderItem> GetOrderItems(int orderID)
        {
            var list = new List<OrderItem>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(@"
                SELECT oi.OrderItemID, oi.OrderID, oi.ProductID, p.Title,
                       oi.Quantity, oi.UnitPrice
                FROM OrderItems oi JOIN Products p ON oi.ProductID = p.ProductID
                WHERE oi.OrderID = @OID", conn);
            cmd.Parameters.AddWithValue("@OID", orderID);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new OrderItem
                {
                    OrderItemID = r.GetInt32(0),
                    OrderID = r.GetInt32(1),
                    ProductID = r.GetInt32(2),
                    ProductTitle = r.GetString(3),
                    Quantity = r.GetInt32(4),
                    UnitPrice = r.GetDecimal(5)
                });
            return list;
        }

        public bool UpdateOrderStatus(int orderID, string status)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("UPDATE Orders SET Status=@Status WHERE OrderID=@OID", conn);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@OID", orderID);
            return cmd.ExecuteNonQuery() > 0;
        }

        private static Order MapOrder(SqlDataReader r) => new Order
        {
            OrderID = r.GetInt32(0),
            CustomerID = r.GetInt32(1),
            CustomerName = r.GetString(2),
            CustomerEmail = r.GetString(3),
            OrderDate = r.GetDateTime(4),
            TotalAmount = r.GetDecimal(5),
            Status = r.GetString(6),
            Notes = r.GetString(7),
            ItemCount = r.GetInt32(8)
        };
    }

    // ─── Report DAL ──────────────────────────────────────────────
    public class ReportDAL
    {
        public List<SalesReportItem> GetProductSalesReport()
        {
            var list = new List<SalesReportItem>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("SELECT ProductTitle, CategoryName, Platform, Price, StockQuantity, TotalSold, TotalRevenue FROM vw_ProductSales ORDER BY TotalRevenue DESC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new SalesReportItem
                {
                    ProductTitle = r.GetString(0),
                    CategoryName = r.GetString(1),
                    Platform = r.IsDBNull(2) ? "" : r.GetString(2),
                    Price = Convert.ToDecimal(r[3]),
                    StockQuantity = Convert.ToInt32(r[4]),
                    TotalSold = Convert.ToInt32(r[5]),
                    TotalRevenue = Convert.ToDecimal(r[6])
                });
            return list;
        }

        public List<CustomerReportItem> GetCustomerPurchaseHistory(int customerID)
        {
            var list = new List<CustomerReportItem>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(@"
                SELECT o.OrderID, o.OrderDate, o.TotalAmount, o.Status, COUNT(oi.OrderItemID) AS ItemCount
                FROM Orders o
                LEFT JOIN OrderItems oi ON o.OrderID = oi.OrderID
                WHERE o.CustomerID = @CustID
                GROUP BY o.OrderID, o.OrderDate, o.TotalAmount, o.Status
                ORDER BY o.OrderDate DESC", conn);
            cmd.Parameters.AddWithValue("@CustID", customerID);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new CustomerReportItem
                {
                    OrderID = r.GetInt32(0),
                    OrderDate = r.GetDateTime(1),
                    TotalAmount = r.GetDecimal(2),
                    Status = r.GetString(3),
                    ItemCount = r.GetInt32(4)
                });
            return list;
        }

        public (decimal totalRevenue, int totalOrders, int totalProducts) GetDashboardStats()
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(@"
                SELECT 
                    (SELECT ISNULL(SUM(TotalAmount),0) FROM Orders WHERE Status='Completed') AS Revenue,
                    (SELECT COUNT(*) FROM Orders) AS Orders,
                    (SELECT COUNT(*) FROM Products WHERE IsAvailable=1) AS Products", conn);
            using var r = cmd.ExecuteReader();
            if (r.Read())
                return (Convert.ToDecimal(r[0]), Convert.ToInt32(r[1]), Convert.ToInt32(r[2]));
            return (0, 0, 0);
        }
    }
}
