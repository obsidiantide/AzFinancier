using Microsoft.Data.Sqlite;
using Azfinancer.Models;

namespace Azfinancer.Services
{
    public class TransactionService
    {
        private readonly string _connectionString;

        public TransactionService(string dbPath = "azfinancier.db")
        {
            _connectionString = "Data Source=" + dbPath;
            CreateTable();
        }

        private void CreateTable()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Transactions (
                    Id TEXT PRIMARY KEY,
                    Type INTEGER NOT NULL,
                    Category INTEGER NOT NULL,
                    Amount REAL NOT NULL,
                    Description TEXT NOT NULL,
                    Date TEXT NOT NULL
                )";
            command.ExecuteNonQuery();
        }

        public void AddTransaction(Transaction transaction)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Transactions (Id, Type, Category, Amount, Description, Date)
                VALUES ($id, $type, $category, $amount, $description, $date)";

            command.Parameters.AddWithValue("$id", transaction.Id.ToString());
            command.Parameters.AddWithValue("$type", (int)transaction.Type);
            command.Parameters.AddWithValue("$category", (int)transaction.Category);
            command.Parameters.AddWithValue("$amount", (double)transaction.Amount);
            command.Parameters.AddWithValue("$description", transaction.Description);
            command.Parameters.AddWithValue("$date", transaction.Date.ToString("o"));

            command.ExecuteNonQuery();
        }

        public bool RemoveTransaction(Guid id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Transactions WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id.ToString());

            return command.ExecuteNonQuery() > 0;
        }

        public List<Transaction> GetAllTransactions()
        {
            return ReadTransactions("SELECT * FROM Transactions ORDER BY Date DESC");
        }

        public List<Transaction> GetTransactionsByType(TransactionType type)
        {
            return ReadTransactions(
                "SELECT * FROM Transactions WHERE Type = $type ORDER BY Date DESC",
                ("$type", (int)type));
        }

        public List<Transaction> GetTransactionsByCategory(Category category)
        {
            return ReadTransactions(
                "SELECT * FROM Transactions WHERE Category = $category ORDER BY Date DESC",
                ("$category", (int)category));
        }

        public List<Transaction> GetTransactionsByDateRange(DateTime from, DateTime to)
        {
            return ReadTransactions(
                "SELECT * FROM Transactions WHERE Date >= $from AND Date <= $to ORDER BY Date DESC",
                ("$from", from.ToString("o")),
                ("$to", to.ToString("o")));
        }

        public decimal GetBalance()
        {
            return GetTotalIncome() - GetTotalExpenses();
        }

        public decimal GetTotalIncome()
        {
            return GetSum((int)TransactionType.Income);
        }

        public decimal GetTotalExpenses()
        {
            return GetSum((int)TransactionType.Expense);
        }

        public Dictionary<Category, decimal> GetExpensesByCategory()
        {
            return GetSumByCategory((int)TransactionType.Expense);
        }

        public Dictionary<Category, decimal> GetIncomeByCategory()
        {
            return GetSumByCategory((int)TransactionType.Income);
        }

        public int GetTransactionCount()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Transactions";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        private decimal GetSum(int type)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT COALESCE(SUM(Amount), 0) FROM Transactions WHERE Type = $type";
            command.Parameters.AddWithValue("$type", type);

            return Convert.ToDecimal(command.ExecuteScalar());
        }

        private Dictionary<Category, decimal> GetSumByCategory(int type)
        {
            var result = new Dictionary<Category, decimal>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT Category, SUM(Amount) FROM Transactions WHERE Type = $type GROUP BY Category";
            command.Parameters.AddWithValue("$type", type);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var category = (Category)reader.GetInt32(0);
                var amount = Convert.ToDecimal(reader.GetDouble(1));
                result[category] = amount;
            }

            return result;
        }

        private List<Transaction> ReadTransactions(string sql, params (string name, object value)[] parameters)
        {
            var list = new List<Transaction>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = sql;

            foreach (var (name, value) in parameters)
            {
                command.Parameters.AddWithValue(name, value);
            }

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var transaction = new Transaction();
                transaction.Id = Guid.Parse(reader.GetString(0));
                transaction.Type = (TransactionType)reader.GetInt32(1);
                transaction.Category = (Category)reader.GetInt32(2);
                transaction.Amount = Convert.ToDecimal(reader.GetDouble(3));
                transaction.Description = reader.GetString(4);
                transaction.Date = DateTime.Parse(reader.GetString(5));
                list.Add(transaction);
            }

            return list;
        }
    }
}
