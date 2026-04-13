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
            CreateTables();
        }

        private void CreateTables()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Transactions (
                    Id TEXT PRIMARY KEY,
                    Type INTEGER NOT NULL,
                    Category INTEGER NOT NULL,
                    Amount REAL NOT NULL,
                    Currency INTEGER NOT NULL DEFAULT 0,
                    Description TEXT NOT NULL,
                    Date TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS BudgetLimits (
                    Category INTEGER PRIMARY KEY,
                    LimitAmount REAL NOT NULL
                )";
            cmd.ExecuteNonQuery();

            // migrate: add Currency column if missing
            try
            {
                var alter = connection.CreateCommand();
                alter.CommandText = "ALTER TABLE Transactions ADD COLUMN Currency INTEGER NOT NULL DEFAULT 0";
                alter.ExecuteNonQuery();
            }
            catch { }
        }

        // --- CRUD ---

        public void AddTransaction(Transaction transaction)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Transactions (Id, Type, Category, Amount, Currency, Description, Date)
                VALUES ($id, $type, $cat, $amt, $cur, $desc, $date)";

            cmd.Parameters.AddWithValue("$id", transaction.Id.ToString());
            cmd.Parameters.AddWithValue("$type", (int)transaction.Type);
            cmd.Parameters.AddWithValue("$cat", (int)transaction.Category);
            cmd.Parameters.AddWithValue("$amt", (double)transaction.Amount);
            cmd.Parameters.AddWithValue("$cur", (int)transaction.Currency);
            cmd.Parameters.AddWithValue("$desc", transaction.Description);
            cmd.Parameters.AddWithValue("$date", transaction.Date.ToString("o"));

            cmd.ExecuteNonQuery();
        }

        public bool RemoveTransaction(Guid id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Transactions WHERE Id = $id";
            cmd.Parameters.AddWithValue("$id", id.ToString());

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateTransaction(Guid id, Category category, decimal amount, Currency currency, string description)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                UPDATE Transactions SET Category = $cat, Amount = $amt, Currency = $cur, Description = $desc
                WHERE Id = $id";

            cmd.Parameters.AddWithValue("$id", id.ToString());
            cmd.Parameters.AddWithValue("$cat", (int)category);
            cmd.Parameters.AddWithValue("$amt", (double)amount);
            cmd.Parameters.AddWithValue("$cur", (int)currency);
            cmd.Parameters.AddWithValue("$desc", description);

            return cmd.ExecuteNonQuery() > 0;
        }

        // --- Queries ---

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
                "SELECT * FROM Transactions WHERE Category = $cat ORDER BY Date DESC",
                ("$cat", (int)category));
        }

        public List<Transaction> GetTransactionsByDateRange(DateTime from, DateTime to)
        {
            return ReadTransactions(
                "SELECT * FROM Transactions WHERE Date >= $from AND Date <= $to ORDER BY Date DESC",
                ("$from", from.ToString("o")),
                ("$to", to.ToString("o")));
        }

        public List<Transaction> SearchByDescription(string keyword)
        {
            return ReadTransactions(
                "SELECT * FROM Transactions WHERE Description LIKE $kw ORDER BY Date DESC",
                ("$kw", "%" + keyword + "%"));
        }

        public List<Transaction> GetMonthTransactions(int year, int month)
        {
            DateTime from = new DateTime(year, month, 1);
            DateTime to = from.AddMonths(1);
            return GetTransactionsByDateRange(from, to);
        }

        // --- Aggregates ---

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

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Transactions";
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // --- Budget Limits ---

        public void SetBudgetLimit(Category category, decimal limit)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO BudgetLimits (Category, LimitAmount) VALUES ($cat, $limit)
                ON CONFLICT(Category) DO UPDATE SET LimitAmount = $limit";

            cmd.Parameters.AddWithValue("$cat", (int)category);
            cmd.Parameters.AddWithValue("$limit", (double)limit);
            cmd.ExecuteNonQuery();
        }

        public Dictionary<Category, decimal> GetAllBudgetLimits()
        {
            var result = new Dictionary<Category, decimal>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Category, LimitAmount FROM BudgetLimits";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var cat = (Category)reader.GetInt32(0);
                var limit = Convert.ToDecimal(reader.GetDouble(1));
                result[cat] = limit;
            }

            return result;
        }

        public bool RemoveBudgetLimit(Category category)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM BudgetLimits WHERE Category = $cat";
            cmd.Parameters.AddWithValue("$cat", (int)category);
            return cmd.ExecuteNonQuery() > 0;
        }

        // --- Export CSV ---

        public string ExportToCsv(List<Transaction> transactions)
        {
            string fileName = "azfinancier_export_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

            using var writer = new StreamWriter(fileName);
            writer.WriteLine("Date,Type,Category,Amount,Currency,Description");

            foreach (var t in transactions)
            {
                string line = t.Date.ToString("yyyy-MM-dd") + ","
                    + t.Type + ","
                    + t.Category + ","
                    + t.Amount.ToString("F2") + ","
                    + t.Currency + ","
                    + "\"" + t.Description.Replace("\"", "\"\"") + "\"";
                writer.WriteLine(line);
            }

            return fileName;
        }

        // --- Private helpers ---

        private decimal GetSum(int type)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT COALESCE(SUM(Amount), 0) FROM Transactions WHERE Type = $type";
            cmd.Parameters.AddWithValue("$type", type);

            return Convert.ToDecimal(cmd.ExecuteScalar());
        }

        private Dictionary<Category, decimal> GetSumByCategory(int type)
        {
            var result = new Dictionary<Category, decimal>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Category, SUM(Amount) FROM Transactions WHERE Type = $type GROUP BY Category";
            cmd.Parameters.AddWithValue("$type", type);

            using var reader = cmd.ExecuteReader();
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

            var cmd = connection.CreateCommand();
            cmd.CommandText = sql;

            foreach (var (name, value) in parameters)
            {
                cmd.Parameters.AddWithValue(name, value);
            }

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var t = new Transaction();
                t.Id = Guid.Parse(reader.GetString(0));
                t.Type = (TransactionType)reader.GetInt32(1);
                t.Category = (Category)reader.GetInt32(2);
                t.Amount = Convert.ToDecimal(reader.GetDouble(3));
                t.Currency = (Currency)reader.GetInt32(4);
                t.Description = reader.GetString(5);
                t.Date = DateTime.Parse(reader.GetString(6));
                list.Add(t);
            }

            return list;
        }
    }
}
