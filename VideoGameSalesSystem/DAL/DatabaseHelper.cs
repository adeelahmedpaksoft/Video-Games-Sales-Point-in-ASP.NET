// =============================================
// DAL - Database Connection Helper
// =============================================
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace VideoGameSalesSystem.DAL
{
    public static class DatabaseHelper
    {
        // Read connection string from App.config
        public static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["VideoGameSalesDB"]?.ConnectionString
            ?? "Server=localhost;Database=VideoGameSalesDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
