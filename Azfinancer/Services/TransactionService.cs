using Microsoft.Data.Sqlite;
using System.Globalization;
using Azfinancer.Models;

namespace Azfinancer.Services
{
    public class TransactionService
    {
        private readonly string _dbPath;

        public TransactionService(string dbPath = "azfinancier.db")
        {
            _dbPath = dbPath;
            CreateTables();
        }

        private SqliteConnection Open()
        {
            var conn = new SqliteConnection("Data Source=" + _dbPath);
            conn.Open();
            return conn;
        }

        private void CreateTables()
        {
            using var conn = Open();
            var cmd = conn.CreateCommand();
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

            try
            {
                var alter = conn.CreateCommand();
                alter.CommandText = "ALTER TABLE Transactions ADD COLUMN Currency INTEGER NOT NULL DEFAULT 0";
                alter.ExecuteNonQuery();
            }
            catch { }
        }


        public void AddTransaction(Transaction t)
        {
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Transactions (Id,Type,Category,Amount,Currency,Description,Date) VALUES ($id,$type,$cat,$amt,$cur,$desc,$date)";
            cmd.Parameters.AddWithValue("$id", t.Id.ToString());
            cmd.Parameters.AddWithValue("$type", (int)t.Type);
            cmd.Parameters.AddWithValue("$cat", (int)t.Category);
            cmd.Parameters.AddWithValue("$amt", (double)t.Amount);
            cmd.Parameters.AddWithValue("$cur", (int)t.Currency);
            cmd.Parameters.AddWithValue("$desc", t.Description);
            cmd.Parameters.AddWithValue("$date", t.Date.ToString("o"));
            cmd.ExecuteNonQuery();
        }

        public bool RemoveTransaction(Guid id)
        {
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Transactions WHERE Id = $id";
            cmd.Parameters.AddWithValue("$id", id.ToString());
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateTransaction(Guid id, Category category, decimal amount, Currency currency, string description)
        {
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Transactions SET Category=$cat, Amount=$amt, Currency=$cur, Description=$desc WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id.ToString());
            cmd.Parameters.AddWithValue("$cat", (int)category);
            cmd.Parameters.AddWithValue("$amt", (double)amount);
            cmd.Parameters.AddWithValue("$cur", (int)currency);
            cmd.Parameters.AddWithValue("$desc", description);
            return cmd.ExecuteNonQuery() > 0;
        }


        public List<Transaction> GetAllTransactions()
            => Query("SELECT * FROM Transactions ORDER BY Date DESC");

        public List<Transaction> GetTransactionsByType(TransactionType type)
            => Query("SELECT * FROM Transactions WHERE Type=$p ORDER BY Date DESC", ("$p", (int)type));

        public List<Transaction> GetTransactionsByDateRange(DateTime from, DateTime to)
            => Query("SELECT * FROM Transactions WHERE Date>=$a AND Date<=$b ORDER BY Date DESC",
                     ("$a", from.ToString("o")), ("$b", to.ToString("o")));

        public List<Transaction> SearchByDescription(string keyword)
            => Query("SELECT * FROM Transactions WHERE Description LIKE $kw ORDER BY Date DESC",
                     ("$kw", "%" + keyword + "%"));

        public List<Transaction> GetMonthTransactions(int year, int month)
        {
            var from = new DateTime(year, month, 1);
            return GetTransactionsByDateRange(from, from.AddMonths(1));
        }

        // ---- Totals ----

        public decimal GetBalance() => GetTotalIncome() - GetTotalExpenses();

        public decimal GetTotalIncome() => GetSum((int)TransactionType.Income);

        public decimal GetTotalExpenses() => GetSum((int)TransactionType.Expense);

        public Dictionary<Category, decimal> GetExpensesByCategory() => GetGrouped((int)TransactionType.Expense);

        public Dictionary<Category, decimal> GetIncomeByCategory() => GetGrouped((int)TransactionType.Income);

        public int GetTransactionCount()
        {
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Transactions";
            return Convert.ToInt32(cmd.ExecuteScalar());
        }


        public void SetBudgetLimit(Category category, decimal limit)
        {
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO BudgetLimits(Category,LimitAmount) VALUES($cat,$lim) ON CONFLICT(Category) DO UPDATE SET LimitAmount=$lim";
            cmd.Parameters.AddWithValue("$cat", (int)category);
            cmd.Parameters.AddWithValue("$lim", (double)limit);
            cmd.ExecuteNonQuery();
        }

        public Dictionary<Category, decimal> GetAllBudgetLimits()
        {
            var result = new Dictionary<Category, decimal>();
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Category, LimitAmount FROM BudgetLimits";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result[(Category)reader.GetInt32(0)] = Convert.ToDecimal(reader.GetDouble(1));
            return result;
        }

        public bool RemoveBudgetLimit(Category category)
        {
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM BudgetLimits WHERE Category=$cat";
            cmd.Parameters.AddWithValue("$cat", (int)category);
            return cmd.ExecuteNonQuery() > 0;
        }


        public string ExportToCsv(List<Transaction> transactions)
        {
            string file = "export_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
            using var w = new StreamWriter(file);
            w.WriteLine("Date,Type,Category,Amount,Currency,Description");
            foreach (var t in transactions)
                w.WriteLine(string.Join(",",
                    t.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    t.Type,
                    t.Category,
                    t.Amount.ToString("F2", CultureInfo.InvariantCulture),
                    t.Currency,
                    CsvQuote(t.Description)));
            return file;
        }

        private static string CsvQuote(string? value)
        {
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }


        public decimal ConvertToAzn(decimal amount, Currency currency)
        {
            return currency switch
            {
                Currency.USD => amount * 1.7m,
                Currency.EUR => amount * 2.0m,
                _ => amount // AZN
            };
        }

        public string GetCurrencyRateInfo()
        {
            return "Exchange rates: 1 USD = 1.70 AZN | 1 EUR = 2.00 AZN";
        }


        private decimal GetSum(int type)
        {
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Amount, Currency FROM Transactions WHERE Type=$t";
            cmd.Parameters.AddWithValue("$t", type);
            decimal total = 0;
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                decimal amount = Convert.ToDecimal(reader.GetDouble(0));
                Currency currency = (Currency)reader.GetInt32(1);
                total += ConvertToAzn(amount, currency);
            }
            return total;
        }

        private Dictionary<Category, decimal> GetGrouped(int type)
        {
            var result = new Dictionary<Category, decimal>();
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Category, Amount, Currency FROM Transactions WHERE Type=$t";
            cmd.Parameters.AddWithValue("$t", type);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Category cat = (Category)reader.GetInt32(0);
                decimal amount = Convert.ToDecimal(reader.GetDouble(1));
                Currency currency = (Currency)reader.GetInt32(2);
                decimal aznAmount = ConvertToAzn(amount, currency);
                if (result.ContainsKey(cat))
                    result[cat] += aznAmount;
                else
                    result[cat] = aznAmount;
            }
            return result;
        }

        private List<Transaction> Query(string sql, params (string name, object value)[] pars)
        {
            var list = new List<Transaction>();
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            foreach (var (name, value) in pars)
                cmd.Parameters.AddWithValue(name, value);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Transaction
                {
                    Id = Guid.Parse(r.GetString(0)),
                    Type = (TransactionType)r.GetInt32(1),
                    Category = (Category)r.GetInt32(2),
                    Amount = Convert.ToDecimal(r.GetDouble(3)),
                    Currency = (Currency)r.GetInt32(4),
                    Description = r.GetString(5),
                    Date = DateTime.Parse(r.GetString(6))
                });
            }
            return list;
        }


        public void DeleteAllTransactions()
        {
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Transactions";
            cmd.ExecuteNonQuery();
        }

        public void ClearAllBudgetLimits()
        {
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM BudgetLimits";
            cmd.ExecuteNonQuery();
        }

        public void ResetDatabase()
        {
            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                DELETE FROM Transactions;
                DELETE FROM BudgetLimits;
                DELETE FROM sqlite_sequence WHERE name='Transactions';
                DELETE FROM sqlite_sequence WHERE name='BudgetLimits';";
            cmd.ExecuteNonQuery();
        }

        public (int TransactionCount, decimal TotalIncome, decimal TotalExpenses, decimal Balance, double DatabaseSizeKB, DateTime? FirstTransactionDate, DateTime? LastTransactionDate) GetDatabaseInfo()
        {
            int count = GetTransactionCount();
            decimal income = GetTotalIncome();
            decimal expenses = GetTotalExpenses();
            decimal balance = income - expenses;

            double sizeKB = 0;
            if (File.Exists(_dbPath))
                sizeKB = new FileInfo(_dbPath).Length / 1024.0;

            DateTime? firstDate = null;
            DateTime? lastDate = null;

            using var conn = Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT MIN(Date), MAX(Date) FROM Transactions";
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                if (!reader.IsDBNull(0))
                    firstDate = DateTime.Parse(reader.GetString(0));
                if (!reader.IsDBNull(1))
                    lastDate = DateTime.Parse(reader.GetString(1));
            }

            return (count, income, expenses, balance, sizeKB, firstDate, lastDate);
        }
    }
}
