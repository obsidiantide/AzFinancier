using Azfinancer.Models;
using Azfinancer.Services;

namespace Azfinancer
{
    internal class Program
    {
        private static TransactionService _service = new();
        private static AiAdvisorService? _aiService;

        static async Task Main(string[] args)
        {
            Console.Title = "AzFinancier - Personal Finance Tracker";
            bool running = true;

            while (running)
            {
                ShowMainMenu();
                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        AddTransaction(TransactionType.Income);
                        break;
                    case "2":
                        AddTransaction(TransactionType.Expense);
                        break;
                    case "3":
                        ViewTransactions();
                        break;
                    case "4":
                        ViewBalance();
                        break;
                    case "5":
                        ViewSummary();
                        break;
                    case "6":
                        DeleteTransaction();
                        break;
                    case "7":
                        FilterTransactions();
                        break;
                    case "8":
                        await AiAdvisorMenu();
                        break;
                    case "0":
                        running = false;
                        PrintColored("\n  Goodbye! Stay financially smart.\n", ConsoleColor.Cyan);
                        break;
                    default:
                        PrintColored("\n  Invalid option. Please try again.\n", ConsoleColor.Red);
                        break;
                }
            }
        }

        static void ShowMainMenu()
        {
            Console.WriteLine();
            PrintColored("  ╔══════════════════════════════════════╗", ConsoleColor.DarkCyan);
            PrintColored("  ║       AzFinancier - Main Menu        ║", ConsoleColor.DarkCyan);
            PrintColored("  ╠══════════════════════════════════════╣", ConsoleColor.DarkCyan);
            PrintColored("  ║  1. Add Income                       ║", ConsoleColor.Green);
            PrintColored("  ║  2. Add Expense                      ║", ConsoleColor.Red);
            PrintColored("  ║  3. View Transactions                ║", ConsoleColor.White);
            PrintColored("  ║  4. View Balance                     ║", ConsoleColor.Yellow);
            PrintColored("  ║  5. View Summary by Category         ║", ConsoleColor.Magenta);
            PrintColored("  ║  6. Delete Transaction               ║", ConsoleColor.DarkRed);
            PrintColored("  ║  7. Filter Transactions              ║", ConsoleColor.DarkYellow);
            PrintColored("  ║  8. AI Financial Advisor             ║", ConsoleColor.Blue);
            PrintColored("  ║  0. Exit                             ║", ConsoleColor.Gray);
            PrintColored("  ╚══════════════════════════════════════╝", ConsoleColor.DarkCyan);
            Console.Write("\n  Select an option: ");
        }

        static void AddTransaction(TransactionType type)
        {
            string label = type == TransactionType.Income ? "INCOME" : "EXPENSE";
            ConsoleColor color = type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red;

            PrintColored($"\n  --- Add {label} ---", color);

            // Show categories
            Category[] categories = type == TransactionType.Income
                ? new[] { Category.Salary, Category.Freelance, Category.Investment, Category.Gift, Category.OtherIncome }
                : new[] { Category.Food, Category.Transport, Category.Housing, Category.Utilities,
                          Category.Entertainment, Category.Healthcare, Category.Education, Category.Shopping, Category.OtherExpense };

            Console.WriteLine("\n  Categories:");
            for (int i = 0; i < categories.Length; i++)
            {
                Console.WriteLine($"    {i + 1}. {categories[i]}");
            }

            Console.Write("\n  Select category: ");
            if (!int.TryParse(Console.ReadLine()?.Trim(), out int catIndex) || catIndex < 1 || catIndex > categories.Length)
            {
                PrintColored("  Invalid category. Transaction cancelled.", ConsoleColor.Red);
                return;
            }

            Console.Write("  Enter amount: $");
            if (!decimal.TryParse(Console.ReadLine()?.Trim(), out decimal amount) || amount <= 0)
            {
                PrintColored("  Invalid amount. Transaction cancelled.", ConsoleColor.Red);
                return;
            }

            Console.Write("  Enter description: ");
            string description = Console.ReadLine()?.Trim() ?? string.Empty;

            var transaction = new Transaction(type, categories[catIndex - 1], amount, description);
            _service.AddTransaction(transaction);

            PrintColored($"\n  {label} of ${amount:F2} added successfully!", color);
        }

        static void ViewTransactions()
        {
            var transactions = _service.GetAllTransactions();

            if (transactions.Count == 0)
            {
                PrintColored("\n  No transactions found.", ConsoleColor.Yellow);
                return;
            }

            PrintColored("\n  --- All Transactions ---", ConsoleColor.Cyan);
            PrintColored($"  {"#",-4} {"Date",-12} {"Type",-9} {"Amount",-12} {"Category",-16} Description", ConsoleColor.DarkGray);
            PrintColored("  " + new string('-', 75), ConsoleColor.DarkGray);

            int index = 1;
            foreach (var t in transactions)
            {
                ConsoleColor c = t.Type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red;
                string sign = t.Type == TransactionType.Income ? "+" : "-";
                string line = $"  {index,-4} {t.Date:yyyy-MM-dd}  {t.Type,-9} {sign}${t.Amount,-10:F2} {t.Category,-16} {t.Description}";
                PrintColored(line, c);
                index++;
            }

            Console.WriteLine($"\n  Total: {transactions.Count} transaction(s)");
        }

        static void ViewBalance()
        {
            decimal balance = _service.GetBalance();
            decimal income = _service.GetTotalIncome();
            decimal expenses = _service.GetTotalExpenses();

            PrintColored("\n  --- Balance Overview ---", ConsoleColor.Cyan);
            PrintColored($"  Total Income:   +${income:F2}", ConsoleColor.Green);
            PrintColored($"  Total Expenses: -${expenses:F2}", ConsoleColor.Red);
            PrintColored("  " + new string('-', 30), ConsoleColor.DarkGray);

            ConsoleColor balColor = balance >= 0 ? ConsoleColor.Green : ConsoleColor.Red;
            string balSign = balance >= 0 ? "+" : "";
            PrintColored($"  Net Balance:    {balSign}${balance:F2}", balColor);
        }

        static void ViewSummary()
        {
            PrintColored("\n  --- Expense Summary by Category ---", ConsoleColor.Magenta);
            var expensesByCategory = _service.GetExpensesByCategory();

            if (expensesByCategory.Count == 0)
            {
                PrintColored("  No expenses recorded yet.", ConsoleColor.Yellow);
            }
            else
            {
                decimal totalExpenses = _service.GetTotalExpenses();
                foreach (var kvp in expensesByCategory.OrderByDescending(x => x.Value))
                {
                    double percent = totalExpenses > 0 ? (double)(kvp.Value / totalExpenses * 100) : 0;
                    int barLen = (int)(percent / 2);
                    string bar = new string('█', barLen);
                    PrintColored($"  {kvp.Key,-16} ${kvp.Value,10:F2}  {percent,5:F1}%  {bar}", ConsoleColor.Red);
                }
            }

            PrintColored("\n  --- Income Summary by Category ---", ConsoleColor.Green);
            var incomeByCategory = _service.GetIncomeByCategory();

            if (incomeByCategory.Count == 0)
            {
                PrintColored("  No income recorded yet.", ConsoleColor.Yellow);
            }
            else
            {
                decimal totalIncome = _service.GetTotalIncome();
                foreach (var kvp in incomeByCategory.OrderByDescending(x => x.Value))
                {
                    double percent = totalIncome > 0 ? (double)(kvp.Value / totalIncome * 100) : 0;
                    int barLen = (int)(percent / 2);
                    string bar = new string('█', barLen);
                    PrintColored($"  {kvp.Key,-16} ${kvp.Value,10:F2}  {percent,5:F1}%  {bar}", ConsoleColor.Green);
                }
            }
        }

        static void DeleteTransaction()
        {
            var transactions = _service.GetAllTransactions();

            if (transactions.Count == 0)
            {
                PrintColored("\n  No transactions to delete.", ConsoleColor.Yellow);
                return;
            }

            PrintColored("\n  --- Delete Transaction ---", ConsoleColor.DarkRed);
            for (int i = 0; i < transactions.Count; i++)
            {
                ConsoleColor c = transactions[i].Type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red;
                string sign = transactions[i].Type == TransactionType.Income ? "+" : "-";
                PrintColored($"  {i + 1}. [{transactions[i].Date:yyyy-MM-dd}] {sign}${transactions[i].Amount:F2} | {transactions[i].Category} | {transactions[i].Description}", c);
            }

            Console.Write("\n  Enter number to delete (0 to cancel): ");
            if (!int.TryParse(Console.ReadLine()?.Trim(), out int idx) || idx < 0 || idx > transactions.Count)
            {
                PrintColored("  Invalid selection.", ConsoleColor.Red);
                return;
            }

            if (idx == 0) return;

            var target = transactions[idx - 1];
            if (_service.RemoveTransaction(target.Id))
                PrintColored("  Transaction deleted successfully.", ConsoleColor.Green);
            else
                PrintColored("  Failed to delete transaction.", ConsoleColor.Red);
        }

        static void FilterTransactions()
        {
            PrintColored("\n  --- Filter Transactions ---", ConsoleColor.DarkYellow);
            Console.WriteLine("  1. By Type (Income/Expense)");
            Console.WriteLine("  2. By Date Range");
            Console.WriteLine("  0. Back");
            Console.Write("\n  Select filter: ");

            string? choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    Console.Write("  Enter type (1=Income, 2=Expense): ");
                    string? typeChoice = Console.ReadLine()?.Trim();
                    TransactionType filterType = typeChoice == "1" ? TransactionType.Income : TransactionType.Expense;
                    var byType = _service.GetTransactionsByType(filterType);
                    DisplayFilteredTransactions(byType, $"{filterType} Transactions");
                    break;

                case "2":
                    Console.Write("  Enter start date (yyyy-MM-dd): ");
                    if (!DateTime.TryParse(Console.ReadLine()?.Trim(), out DateTime from))
                    {
                        PrintColored("  Invalid date.", ConsoleColor.Red);
                        return;
                    }
                    Console.Write("  Enter end date (yyyy-MM-dd): ");
                    if (!DateTime.TryParse(Console.ReadLine()?.Trim(), out DateTime to))
                    {
                        PrintColored("  Invalid date.", ConsoleColor.Red);
                        return;
                    }
                    var byDate = _service.GetTransactionsByDateRange(from, to.AddDays(1));
                    DisplayFilteredTransactions(byDate, $"Transactions from {from:yyyy-MM-dd} to {to:yyyy-MM-dd}");
                    break;

                case "0":
                    return;

                default:
                    PrintColored("  Invalid option.", ConsoleColor.Red);
                    break;
            }
        }

        static void DisplayFilteredTransactions(List<Transaction> transactions, string title)
        {
            if (transactions.Count == 0)
            {
                PrintColored($"\n  No transactions found for: {title}", ConsoleColor.Yellow);
                return;
            }

            PrintColored($"\n  --- {title} ---", ConsoleColor.Cyan);
            foreach (var t in transactions)
            {
                ConsoleColor c = t.Type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red;
                string sign = t.Type == TransactionType.Income ? "+" : "-";
                PrintColored($"  [{t.Date:yyyy-MM-dd}] {sign}${t.Amount:F2} | {t.Category,-16} | {t.Description}", c);
            }
            Console.WriteLine($"\n  Found: {transactions.Count} transaction(s)");
        }

        static async Task AiAdvisorMenu()
        {
            if (_aiService == null)
            {
                string? apiKey = AiAdvisorService.LoadApiKey();

                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    PrintColored("\n  --- AI Advisor Setup ---", ConsoleColor.Blue);
                    PrintColored("  To use the AI Advisor, you need a Groq API key.", ConsoleColor.White);
                    PrintColored("  Get one free at: https://console.groq.com/keys\n", ConsoleColor.DarkGray);
                    Console.Write("  Enter your Groq API key: ");
                    apiKey = Console.ReadLine()?.Trim();

                    if (string.IsNullOrWhiteSpace(apiKey))
                    {
                        PrintColored("  No API key provided. Returning to menu.", ConsoleColor.Red);
                        return;
                    }

                    AiAdvisorService.SaveApiKey(apiKey);
                    PrintColored("  API key saved!\n", ConsoleColor.Green);
                }

                _aiService = new AiAdvisorService(apiKey);
            }

            bool inAiMenu = true;
            while (inAiMenu)
            {
                Console.WriteLine();
                PrintColored("  ╔══════════════════════════════════════╗", ConsoleColor.Blue);
                PrintColored("  ║       AI Financial Advisor           ║", ConsoleColor.Blue);
                PrintColored("  ╠══════════════════════════════════════╣", ConsoleColor.Blue);
                PrintColored("  ║  1. Ask a financial question         ║", ConsoleColor.Cyan);
                PrintColored("  ║  2. Get budget plan                  ║", ConsoleColor.Cyan);
                PrintColored("  ║  3. Get savings tips                 ║", ConsoleColor.Cyan);
                PrintColored("  ║  4. Spending analysis                ║", ConsoleColor.Cyan);
                PrintColored("  ║  5. Reset API key                    ║", ConsoleColor.DarkGray);
                PrintColored("  ║  0. Back to main menu                ║", ConsoleColor.Gray);
                PrintColored("  ╚══════════════════════════════════════╝", ConsoleColor.Blue);
                Console.Write("\n  Select an option: ");

                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        Console.Write("\n  Your question: ");
                        string? question = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(question))
                        {
                            PrintColored("\n  Thinking...", ConsoleColor.DarkGray);
                            string answer = await _aiService.GetFinancialAdviceAsync(question, _service);
                            PrintColored("\n  --- AI Advisor ---", ConsoleColor.Blue);
                            PrintColored($"  {answer}", ConsoleColor.White);
                        }
                        break;

                    case "2":
                        PrintColored("\n  Generating budget plan...", ConsoleColor.DarkGray);
                        string budget = await _aiService.GetBudgetPlanAsync(_service);
                        PrintColored("\n  --- Budget Plan ---", ConsoleColor.Blue);
                        PrintColored($"  {budget}", ConsoleColor.White);
                        break;

                    case "3":
                        PrintColored("\n  Generating savings tips...", ConsoleColor.DarkGray);
                        string tips = await _aiService.GetSavingsTipsAsync(_service);
                        PrintColored("\n  --- Savings Tips ---", ConsoleColor.Blue);
                        PrintColored($"  {tips}", ConsoleColor.White);
                        break;

                    case "4":
                        PrintColored("\n  Analyzing spending...", ConsoleColor.DarkGray);
                        string analysis = await _aiService.GetSpendingAnalysisAsync(_service);
                        PrintColored("\n  --- Spending Analysis ---", ConsoleColor.Blue);
                        PrintColored($"  {analysis}", ConsoleColor.White);
                        break;

                    case "5":
                        Console.Write("\n  Enter new Groq API key: ");
                        string? newKey = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(newKey))
                        {
                            AiAdvisorService.SaveApiKey(newKey);
                            _aiService = new AiAdvisorService(newKey);
                            PrintColored("  API key updated!", ConsoleColor.Green);
                        }
                        break;

                    case "0":
                        inAiMenu = false;
                        break;

                    default:
                        PrintColored("  Invalid option.", ConsoleColor.Red);
                        break;
                }
            }
        }

        static void PrintColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}
