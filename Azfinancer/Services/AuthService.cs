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

        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100_000;

        private static string HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return $"pbkdf2${Iterations}${Convert.ToHexString(salt)}${Convert.ToHexString(hash)}";
        }

        private static string LegacySha256(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        private static bool VerifyPassword(string password, string stored, out bool needsRehash)
        {
            needsRehash = false;
            var parts = stored.Split('$');
            if (parts.Length == 4 && parts[0] == "pbkdf2" && int.TryParse(parts[1], out var iterations))
            {
                try
                {
                    var salt = Convert.FromHexString(parts[2]);
                    var expected = Convert.FromHexString(parts[3]);
                    var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
                    needsRehash = iterations < Iterations;
                    return CryptographicOperations.FixedTimeEquals(actual, expected);
                }
                catch (FormatException)
                {
                    return false;
                }
            }

            // accounts created before salted hashing stored a plain sha256 hex digest
            var legacy = Encoding.ASCII.GetBytes(LegacySha256(password));
            var ok = CryptographicOperations.FixedTimeEquals(legacy, Encoding.ASCII.GetBytes(stored.ToUpperInvariant()));
            needsRehash = ok;
            return ok;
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
                return false;
            }
        }

        public bool Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return false;

            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Username, CreatedAt, PasswordHash FROM Users WHERE Username = $user";
            cmd.Parameters.AddWithValue("$user", username.ToLower());

            User user;
            string storedHash;
            using (var reader = cmd.ExecuteReader())
            {
                if (!reader.Read())
                    return false;

                user = new User
                {
                    Id = Guid.Parse(reader.GetString(0)),
                    Username = reader.GetString(1),
                    CreatedAt = DateTime.Parse(reader.GetString(2))
                };
                storedHash = reader.GetString(3);
            }

            if (!VerifyPassword(password, storedHash, out var needsRehash))
                return false;

            if (needsRehash)
            {
                var update = conn.CreateCommand();
                update.CommandText = "UPDATE Users SET PasswordHash = $pass WHERE Id = $id";
                update.Parameters.AddWithValue("$pass", HashPassword(password));
                update.Parameters.AddWithValue("$id", user.Id.ToString());
                update.ExecuteNonQuery();
            }

            _currentUser = user;
            return true;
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
