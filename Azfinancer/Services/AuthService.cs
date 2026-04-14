using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using Azfinancer.Models;

namespace Azfinancer.Services
{
    public class AuthService
    {
        private readonly string _dbPath;
        private User? _currentUser;

        public AuthService(string dbPath = "azfinancier.db")
        {
            _dbPath = dbPath;
            EnsureUserTable();
        }

        public User? CurrentUser => _currentUser;
        public bool IsLoggedIn => _currentUser != null;
        public Guid? CurrentUserId => _currentUser?.Id;

        private SqliteConnection Open()
        {
            var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            return conn;
        }

        private void EnsureUserTable()
        {
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id TEXT PRIMARY KEY,
                    Username TEXT UNIQUE NOT NULL,
                    PasswordHash TEXT NOT NULL,
                    CreatedAt TEXT NOT NULL
                );";
            cmd.ExecuteNonQuery();

            // Try to add UserId columns to existing tables
            try
            {
                cmd.CommandText = "ALTER TABLE Transactions ADD COLUMN UserId TEXT DEFAULT '';";
                cmd.ExecuteNonQuery();
            }
            catch { }

            try
            {
                cmd.CommandText = "ALTER TABLE BudgetLimits ADD COLUMN UserId TEXT DEFAULT '';";
                cmd.ExecuteNonQuery();
            }
            catch { }
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        public bool Register(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            if (username.Length < 3 || password.Length < 4)
                return false;

            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Users (Id, Username, PasswordHash, CreatedAt) VALUES ($id, $user, $pass, $date)";
            cmd.Parameters.AddWithValue("$id", Guid.NewGuid().ToString());
            cmd.Parameters.AddWithValue("$user", username.ToLower());
            cmd.Parameters.AddWithValue("$pass", HashPassword(password));
            cmd.Parameters.AddWithValue("$date", DateTime.Now.ToString("o"));

            try
            {
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false; // Username already exists
            }
        }

        public bool Login(string username, string password)
        {
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Username, CreatedAt FROM Users WHERE Username = $user AND PasswordHash = $pass";
            cmd.Parameters.AddWithValue("$user", username.ToLower());
            cmd.Parameters.AddWithValue("$pass", HashPassword(password));

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                _currentUser = new User
                {
                    Id = Guid.Parse(reader.GetString(0)),
                    Username = reader.GetString(1),
                    CreatedAt = DateTime.Parse(reader.GetString(2))
                };
                return true;
            }
            return false;
        }

        public void Logout()
        {
            _currentUser = null;
        }

        public List<User> GetAllUsers()
        {
            var users = new List<User>();
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Username, CreatedAt FROM Users ORDER BY CreatedAt";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    Id = Guid.Parse(reader.GetString(0)),
                    Username = reader.GetString(1),
                    CreatedAt = DateTime.Parse(reader.GetString(2))
                });
            }
            return users;
        }

        public bool DeleteUser(Guid userId)
        {
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Users WHERE Id = $id";
            cmd.Parameters.AddWithValue("$id", userId.ToString());
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
