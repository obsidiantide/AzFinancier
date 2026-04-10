using System.Text.Json;
using Azfinancer.Models;

namespace Azfinancer.Services
{
    public class TransactionService
    {
        private readonly string _filePath;
        private List<Transaction> _transactions;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        public TransactionService(string filePath = "transactions.json")
        {
            _filePath = filePath;
            _transactions = LoadFromFile();
        }

        public void AddTransaction(Transaction transaction)
        {
            _transactions.Add(transaction);
            SaveToFile();
        }

        public bool RemoveTransaction(Guid id)
        {
            var transaction = _transactions.FirstOrDefault(t => t.Id == id);
            if (transaction == null) return false;

            _transactions.Remove(transaction);
            SaveToFile();
            return true;
        }

        public List<Transaction> GetAllTransactions()
        {
            return _transactions.OrderByDescending(t => t.Date).ToList();
        }

        public List<Transaction> GetTransactionsByType(TransactionType type)
        {
            return _transactions
                .Where(t => t.Type == type)
                .OrderByDescending(t => t.Date)
                .ToList();
        }

        public List<Transaction> GetTransactionsByCategory(Category category)
        {
            return _transactions
                .Where(t => t.Category == category)
                .OrderByDescending(t => t.Date)
                .ToList();
        }

        public List<Transaction> GetTransactionsByDateRange(DateTime from, DateTime to)
        {
            return _transactions
                .Where(t => t.Date >= from && t.Date <= to)
                .OrderByDescending(t => t.Date)
                .ToList();
        }

        public decimal GetBalance()
        {
            decimal income = _transactions
                .Where(t => t.Type == TransactionType.Income)
                .Sum(t => t.Amount);

            decimal expense = _transactions
                .Where(t => t.Type == TransactionType.Expense)
                .Sum(t => t.Amount);

            return income - expense;
        }

        public decimal GetTotalIncome()
        {
            return _transactions
                .Where(t => t.Type == TransactionType.Income)
                .Sum(t => t.Amount);
        }

        public decimal GetTotalExpenses()
        {
            return _transactions
                .Where(t => t.Type == TransactionType.Expense)
                .Sum(t => t.Amount);
        }

        public Dictionary<Category, decimal> GetExpensesByCategory()
        {
            return _transactions
                .Where(t => t.Type == TransactionType.Expense)
                .GroupBy(t => t.Category)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));
        }

        public Dictionary<Category, decimal> GetIncomeByCategory()
        {
            return _transactions
                .Where(t => t.Type == TransactionType.Income)
                .GroupBy(t => t.Category)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));
        }

        public int GetTransactionCount() => _transactions.Count;

        private List<Transaction> LoadFromFile()
        {
            if (!File.Exists(_filePath))
                return new List<Transaction>();

            try
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<Transaction>>(json, JsonOptions)
                       ?? new List<Transaction>();
            }
            catch
            {
                return new List<Transaction>();
            }
        }

        private void SaveToFile()
        {
            string json = JsonSerializer.Serialize(_transactions, JsonOptions);
            File.WriteAllText(_filePath, json);
        }
    }
}
