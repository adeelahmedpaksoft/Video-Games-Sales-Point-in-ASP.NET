// =============================================
// DAL - Product Data Access Layer
// =============================================
using Microsoft.Data.SqlClient;
using VideoGameSalesSystem.Models;

namespace VideoGameSalesSystem.DAL
{
    public class ProductDAL
    {
        private const string SelectBase = @"
            SELECT p.ProductID, p.Title, p.CategoryID, c.CategoryName,
                   p.Price, p.StockQuantity, p.Platform, p.Publisher,
                   p.ReleaseYear, p.Description, p.IsAvailable, p.CreatedAt
            FROM Products p
            JOIN Categories c ON p.CategoryID = c.CategoryID";

        public List<Product> GetAllProducts()
        {
            var list = new List<Product>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(SelectBase + " ORDER BY p.Title", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapProduct(r));
            return list;
        }

        public List<Product> GetAvailableProducts()
        {
            var list = new List<Product>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(SelectBase + " WHERE p.IsAvailable=1 AND p.StockQuantity>0 ORDER BY p.Title", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapProduct(r));
            return list;
        }

        public List<Product> SearchProducts(string keyword, int categoryID = 0)
        {
            var list = new List<Product>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var sql = SelectBase + " WHERE p.IsAvailable=1 AND (p.Title LIKE @kw OR p.Publisher LIKE @kw OR c.CategoryName LIKE @kw)";
            if (categoryID > 0) sql += " AND p.CategoryID=@catID";
            sql += " ORDER BY p.Title";
            var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@kw", $"%{keyword}%");
            if (categoryID > 0) cmd.Parameters.AddWithValue("@catID", categoryID);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapProduct(r));
            return list;
        }

        public List<Product> GetLowStockProducts(int threshold = 10)
        {
            var list = new List<Product>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(SelectBase + " WHERE p.StockQuantity <= @threshold ORDER BY p.StockQuantity", conn);
            cmd.Parameters.AddWithValue("@threshold", threshold);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapProduct(r));
            return list;
        }

        public Product? GetProductByID(int productID)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(SelectBase + " WHERE p.ProductID=@id", conn);
            cmd.Parameters.AddWithValue("@id", productID);
            using var r = cmd.ExecuteReader();
            if (r.Read()) return MapProduct(r);
            return null;
        }

        public bool AddProduct(Product p)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(@"
                INSERT INTO Products (Title, CategoryID, Price, StockQuantity, Platform, Publisher, ReleaseYear, Description, IsAvailable)
                VALUES (@Title, @CatID, @Price, @Stock, @Platform, @Publisher, @Year, @Desc, @Available)", conn);
            SetParams(cmd, p);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateProduct(Product p)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(@"
                UPDATE Products SET Title=@Title, CategoryID=@CatID, Price=@Price,
                StockQuantity=@Stock, Platform=@Platform, Publisher=@Publisher,
                ReleaseYear=@Year, Description=@Desc, IsAvailable=@Available
                WHERE ProductID=@ID", conn);
            SetParams(cmd, p);
            cmd.Parameters.AddWithValue("@ID", p.ProductID);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteProduct(int productID)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("UPDATE Products SET IsAvailable=0 WHERE ProductID=@ID", conn);
            cmd.Parameters.AddWithValue("@ID", productID);
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<Category> GetCategories()
        {
            var list = new List<Category>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("SELECT CategoryID, CategoryName, ISNULL(Description,'') FROM Categories ORDER BY CategoryName", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Category { CategoryID = r.GetInt32(0), CategoryName = r.GetString(1), Description = r.GetString(2) });
            return list;
        }

        public bool AddCategory(string name, string desc)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("INSERT INTO Categories (CategoryName, Description) VALUES (@Name, @Desc)", conn);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Desc", desc);
            return cmd.ExecuteNonQuery() > 0;
        }

        private static void SetParams(SqlCommand cmd, Product p)
        {
            cmd.Parameters.AddWithValue("@Title", p.Title);
            cmd.Parameters.AddWithValue("@CatID", p.CategoryID);
            cmd.Parameters.AddWithValue("@Price", p.Price);
            cmd.Parameters.AddWithValue("@Stock", p.StockQuantity);
            cmd.Parameters.AddWithValue("@Platform", p.Platform);
            cmd.Parameters.AddWithValue("@Publisher", p.Publisher);
            cmd.Parameters.AddWithValue("@Year", p.ReleaseYear);
            cmd.Parameters.AddWithValue("@Desc", p.Description);
            cmd.Parameters.AddWithValue("@Available", p.IsAvailable);
        }

        private static Product MapProduct(SqlDataReader r) => new Product
        {
            ProductID = r.GetInt32(0),
            Title = r.GetString(1),
            CategoryID = r.GetInt32(2),
            CategoryName = r.GetString(3),
            Price = r.GetDecimal(4),
            StockQuantity = r.GetInt32(5),
            Platform = r.IsDBNull(6) ? "" : r.GetString(6),
            Publisher = r.IsDBNull(7) ? "" : r.GetString(7),
            ReleaseYear = r.IsDBNull(8) ? 0 : r.GetInt32(8),
            Description = r.IsDBNull(9) ? "" : r.GetString(9),
            IsAvailable = r.GetBoolean(10),
            CreatedAt = r.GetDateTime(11)
        };
    }
}
