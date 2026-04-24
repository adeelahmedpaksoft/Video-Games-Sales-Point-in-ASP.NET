// =============================================
// DAL - User Data Access Layer
// =============================================
using Microsoft.Data.SqlClient;
using VideoGameSalesSystem.Models;

namespace VideoGameSalesSystem.DAL
{
    public class UserDAL
    {
        public User? GetUserByCredentials(string username, string passwordHash)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(@"
                SELECT u.UserID, u.Username, u.PasswordHash, u.FullName, u.Email,
                       u.RoleID, r.RoleName, u.IsActive, u.CreatedAt
                FROM Users u
                JOIN Roles r ON u.RoleID = r.RoleID
                WHERE u.Username = @Username AND u.PasswordHash = @PasswordHash AND u.IsActive = 1", conn);
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
                return MapUser(reader);
            return null;
        }

        public bool UsernameExists(string username)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @Username", conn);
            cmd.Parameters.AddWithValue("@Username", username);
            return (int)cmd.ExecuteScalar()! > 0;
        }

        public bool EmailExists(string email)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email = @Email", conn);
            cmd.Parameters.AddWithValue("@Email", email);
            return (int)cmd.ExecuteScalar()! > 0;
        }

        public bool RegisterUser(User user)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(@"
                INSERT INTO Users (Username, PasswordHash, FullName, Email, RoleID)
                VALUES (@Username, @PasswordHash, @FullName, @Email, @RoleID)", conn);
            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@FullName", user.FullName);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@RoleID", 3); // Always register as Customer
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<User> GetAllUsers()
        {
            var users = new List<User>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(@"
                SELECT u.UserID, u.Username, u.PasswordHash, u.FullName, u.Email,
                       u.RoleID, r.RoleName, u.IsActive, u.CreatedAt
                FROM Users u JOIN Roles r ON u.RoleID = r.RoleID
                ORDER BY u.UserID", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                users.Add(MapUser(reader));
            return users;
        }

        public bool UpdateUserRole(int userID, int roleID)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("UPDATE Users SET RoleID = @RoleID WHERE UserID = @UserID", conn);
            cmd.Parameters.AddWithValue("@RoleID", roleID);
            cmd.Parameters.AddWithValue("@UserID", userID);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool ToggleUserActive(int userID, bool isActive)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("UPDATE Users SET IsActive = @IsActive WHERE UserID = @UserID", conn);
            cmd.Parameters.AddWithValue("@IsActive", isActive);
            cmd.Parameters.AddWithValue("@UserID", userID);
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<Role> GetAllRoles()
        {
            var roles = new List<Role>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("SELECT RoleID, RoleName FROM Roles", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                roles.Add(new Role { RoleID = reader.GetInt32(0), RoleName = reader.GetString(1) });
            return roles;
        }

        private static User MapUser(SqlDataReader r) => new User
        {
            UserID = r.GetInt32(0),
            Username = r.GetString(1),
            PasswordHash = r.GetString(2),
            FullName = r.GetString(3),
            Email = r.GetString(4),
            RoleID = r.GetInt32(5),
            RoleName = r.GetString(6),
            IsActive = r.GetBoolean(7),
            CreatedAt = r.GetDateTime(8)
        };
    }
}
