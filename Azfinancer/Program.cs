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
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "AzFinancier - Personal Finance Tracker";
            ShowWelcome();

            bool running = true;
            while (running)
            {
                ShowMainMenu();
                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": AddTransaction(TransactionType.Income); break;
                    case "2": AddTransaction(TransactionType.Expense); break;
                    case "3": ViewTransactions(); break;
                    case "4": ViewBalance(); break;
                    case "5": ViewSummary(); break;
                    case "6": EditTransaction(); break;
                    case "7": DeleteTransaction(); break;
                    case "8": FilterAndSearch(); break;
                    case "9": MonthlyReport(); break;
                    case "10": BudgetLimitsMenu(); break;
                    case "11": ExportCsv(); break;
                    case "12": await AiAdvisorMenu(); break;
                    case "0":
                        running = false;
                        PrintColored("\n  Goodbye! Stay financially smart. 👋\n", ConsoleColor.Cyan);
                        break;
                    default:
                        PrintColored("\n  Invalid option. Please try again.", ConsoleColor.Red);
                        break;
                }
            }
        }

        // ═══════════════════════════════════════
        //  UI
        // ═══════════════════════════════════════

        static void ShowWelcome()
        {
            Console.Clear();
            PrintColored("", ConsoleColor.Cyan);
            PrintColored("     ╔═══════════════════════════════════════════════╗", ConsoleColor.Cyan);
            PrintColored("     ║                                               ║", ConsoleColor.Cyan);
            PrintColored("     ║       ₼  A z F i n a n c i e r  ₼            ║", ConsoleColor.Cyan);
            PrintColored("     ║       Personal Finance Tracker                ║", ConsoleColor.Cyan);
            PrintColored("     ║                                               ║", ConsoleColor.Cyan);
            PrintColored("     ╚═══════════════════════════════════════════════╝", ConsoleColor.Cyan);

            int count = _service.GetTransactionCount();
            decimal balance = _service.GetBalance();
            ConsoleColor balColor = balance >= 0 ? ConsoleColor.Green : ConsoleColor.Red;

            PrintColored($"\n     Transactions: {count}    Balance: {balance:F2}₼", balColor);
            PrintColored("     " + new string('─', 47), ConsoleColor.DarkGray);
        }

        static void ShowMainMenu()
        {
            Console.WriteLine();
            PrintColored("  ╔════════════════════════════════════════════╗", ConsoleColor.DarkCyan);
            PrintColored("  ║           AzFinancier - Main Menu          ║", ConsoleColor.DarkCyan);
            PrintColored("  ╠════════════════════════════════════════════╣", ConsoleColor.DarkCyan);
            PrintColored("  ║                                            ║", ConsoleColor.DarkCyan);
            PrintColored("  ║   1.  ➕  Add Income                       ║", ConsoleColor.Green);
            PrintColored("  ║   2.  ➖  Add Expense                      ║", ConsoleColor.Red);
            PrintColored("  ║   3.  📋  View Transactions                ║", ConsoleColor.White);
            PrintColored("  ║   4.  💰  View Balance                     ║", ConsoleColor.Yellow);
            PrintColored("  ║   5.  📊  Summary by Category              ║", ConsoleColor.Magenta);
            PrintColored("  ║   6.  ✏️   Edit Transaction                 ║", ConsoleColor.White);
            PrintColored("  ║   7.  🗑️   Delete Transaction               ║", ConsoleColor.DarkRed);
            PrintColored("  ║   8.  🔍  Filter & Search                  ║", ConsoleColor.DarkYellow);
            PrintColored("  ║   9.  📅  Monthly Report                   ║", ConsoleColor.Cyan);
            PrintColored("  ║  10.  🎯  Budget Limits                    ║", ConsoleColor.DarkMagenta);
            PrintColored("  ║  11.  📁  Export to CSV                    ║", ConsoleColor.DarkGray);
            PrintColored("  ║  12.  🤖  AI Financial Advisor             ║", ConsoleColor.Blue);
            PrintColored("  ║   0.  🚪  Exit                             ║", ConsoleColor.Gray);
            PrintColored("  ║                                            ║", ConsoleColor.DarkCyan);
            PrintColored("  ╚════════════════════════════════════════════╝", ConsoleColor.DarkCyan);
            Console.Write("\n  Select an option: ");
        }

        // ═══════════════════════════════════════
        //  ADD TRANSACTION
        // ═══════════════════════════════════════

        static void AddTransaction(TransactionType type)
        {
            string label = type == TransactionType.Income ? "INCOME" : "EXPENSE";
            ConsoleColor color = type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red;

            PrintColored($"\n  --- Add {label} ---", color);

            Category[] categories = GetCategoriesForType(type);

            Console.WriteLine("\n  Categories:");
            for (int i = 0; i < categories.Length; i++)
                Console.WriteLine($"    {i + 1}. {categories[i]}");

            Console.Write("\n  Select category: ");
            if (!int.TryParse(Console.ReadLine()?.Trim(), out int catIndex) || catIndex < 1 || catIndex > categories.Length)
            {
                PrintColored("  Invalid category. Cancelled.", ConsoleColor.Red);
                return;
            }

            Console.Write("  Enter amount: ");
            if (!decimal.TryParse(Console.ReadLine()?.Trim(), out decimal amount) || amount <= 0)
            {
                PrintColored("  Invalid amount. Cancelled.", ConsoleColor.Red);
                return;
            }

            Currency currency = SelectCurrency();

            Console.Write("  Enter description: ");
            string description = Console.ReadLine()?.Trim() ?? "";

            var transaction = new Transaction(type, categories[catIndex - 1], amount, currency, description);
            _service.AddTransaction(transaction);

            PrintColored($"\n  {label} of {amount:F2}{transaction.CurrencySymbol} added!", color);

            // Check budget limit warning
            if (type == TransactionType.Expense)
                CheckBudgetWarning(categories[catIndex - 1]);
        }

        // ═══════════════════════════════════════
        //  VIEW TRANSACTIONS
        // ═══════════════════════════════════════

        static void ViewTransactions()
        {
            var transactions = _service.GetAllTransactions();

            if (transactions.Count == 0)
            {
                PrintColored("\n  No transactions found.", ConsoleColor.Yellow);
                return;
            }

            PrintColored("\n  --- All Transactions ---", ConsoleColor.Cyan);
            PrintColored($"  {"#",-4} {"Date",-12} {"Type",-9} {"Amount",-14} {"Category",-16} Description", ConsoleColor.DarkGray);
            PrintColored("  " + new string('─', 78), ConsoleColor.DarkGray);

            int index = 1;
            foreach (var t in transactions)
            {
                ConsoleColor c = t.Type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red;
                string sign = t.Type == TransactionType.Income ? "+" : "-";
                string amountStr = $"{sign}{t.Amount:F2}{t.CurrencySymbol}";
                PrintColored($"  {index,-4} {t.Date:yyyy-MM-dd}  {t.Type,-9} {amountStr,-14} {t.Category,-16} {t.Description}", c);
                index++;
            }

            Console.WriteLine($"\n  Total: {transactions.Count} transaction(s)");
        }

        // ═══════════════════════════════════════
        //  BALANCE
        // ═══════════════════════════════════════

        static void ViewBalance()
        {
            decimal balance = _service.GetBalance();
            decimal income = _service.GetTotalIncome();
            decimal expenses = _service.GetTotalExpenses();

            PrintColored("\n  ╔══════════════════════════════╗", ConsoleColor.Cyan);
            PrintColored("  ║      Balance Overview         ║", ConsoleColor.Cyan);
            PrintColored("  ╠══════════════════════════════╣", ConsoleColor.Cyan);
            PrintColored($"  ║  Income:   +{income,12:F2}₼  ║", ConsoleColor.Green);
            PrintColored($"  ║  Expenses: -{expenses,12:F2}₼  ║", ConsoleColor.Red);
            PrintColored("  ╠══════════════════════════════╣", ConsoleColor.Cyan);

            ConsoleColor balColor = balance >= 0 ? ConsoleColor.Green : ConsoleColor.Red;
            string balSign = balance >= 0 ? "+" : "";
            PrintColored($"  ║  Balance: {balSign}{balance,13:F2}₼  ║", balColor);
            PrintColored("  ╚══════════════════════════════╝", ConsoleColor.Cyan);
        }

        // ═══════════════════════════════════════
        //  SUMMARY
        // ═══════════════════════════════════════

        static void ViewSummary()
        {
            var limits = _service.GetAllBudgetLimits();

            PrintColored("\n  --- Expense Summary by Category ---", ConsoleColor.Magenta);
            var expByCat = _service.GetExpensesByCategory();

            if (expByCat.Count == 0)
            {
                PrintColored("  No expenses recorded yet.", ConsoleColor.Yellow);
            }
            else
            {
                decimal total = _service.GetTotalExpenses();
                foreach (var kvp in expByCat.OrderByDescending(x => x.Value))
                {
                    double pct = total > 0 ? (double)(kvp.Value / total * 100) : 0;
                    int barLen = (int)(pct / 2);
                    string bar = new string('█', barLen);
                    string limitWarning = "";

                    if (limits.ContainsKey(kvp.Key) && kvp.Value > limits[kvp.Key])
                        limitWarning = " ⚠️ OVER LIMIT!";

                    PrintColored($"  {kvp.Key,-16} {kvp.Value,10:F2}₼  {pct,5:F1}%  {bar}{limitWarning}", ConsoleColor.Red);
                }
            }

            PrintColored("\n  --- Income Summary by Category ---", ConsoleColor.Green);
            var incByCat = _service.GetIncomeByCategory();

            if (incByCat.Count == 0)
            {
                PrintColored("  No income recorded yet.", ConsoleColor.Yellow);
            }
            else
            {
                decimal total = _service.GetTotalIncome();
                foreach (var kvp in incByCat.OrderByDescending(x => x.Value))
                {
                    double pct = total > 0 ? (double)(kvp.Value / total * 100) : 0;
                    int barLen = (int)(pct / 2);
                    string bar = new string('█', barLen);
                    PrintColored($"  {kvp.Key,-16} {kvp.Value,10:F2}₼  {pct,5:F1}%  {bar}", ConsoleColor.Green);
                }
            }
        }

        // ═══════════════════════════════════════
        //  EDIT TRANSACTION
        // ═══════════════════════════════════════

        static void EditTransaction()
        {
            var transactions = _service.GetAllTransactions();
            if (transactions.Count == 0)
            {
                PrintColored("\n  No transactions to edit.", ConsoleColor.Yellow);
                return;
            }

            PrintColored("\n  --- Edit Transaction ---", ConsoleColor.White);
            PrintTransactionList(transactions);

            Console.Write("\n  Enter number to edit (0 to cancel): ");
            if (!int.TryParse(Console.ReadLine()?.Trim(), out int idx) || idx < 0 || idx > transactions.Count)
            {
                PrintColored("  Invalid selection.", ConsoleColor.Red);
                return;
            }
            if (idx == 0) return;

            var target = transactions[idx - 1];
            PrintColored($"\n  Current: {target}", ConsoleColor.DarkGray);

            Category[] categories = GetCategoriesForType(target.Type);
            Console.WriteLine("\n  Categories (press Enter to keep current):");
            for (int i = 0; i < categories.Length; i++)
                Console.WriteLine($"    {i + 1}. {categories[i]}");

            Console.Write($"  Category [{target.Category}]: ");
            string? catInput = Console.ReadLine()?.Trim();
            Category newCat = target.Category;
            if (!string.IsNullOrEmpty(catInput) && int.TryParse(catInput, out int ci) && ci >= 1 && ci <= categories.Length)
                newCat = categories[ci - 1];

            Console.Write($"  Amount [{target.Amount:F2}]: ");
            string? amtInput = Console.ReadLine()?.Trim();
            decimal newAmt = target.Amount;
            if (!string.IsNullOrEmpty(amtInput) && decimal.TryParse(amtInput, out decimal a) && a > 0)
                newAmt = a;

            Console.Write($"  Currency [{target.Currency}] (1=AZN 2=USD 3=EUR): ");
            string? curInput = Console.ReadLine()?.Trim();
            Currency newCur = target.Currency;
            if (curInput == "1") newCur = Currency.AZN;
            else if (curInput == "2") newCur = Currency.USD;
            else if (curInput == "3") newCur = Currency.EUR;

            Console.Write($"  Description [{target.Description}]: ");
            string? descInput = Console.ReadLine()?.Trim();
            string newDesc = string.IsNullOrEmpty(descInput) ? target.Description : descInput;

            if (_service.UpdateTransaction(target.Id, newCat, newAmt, newCur, newDesc))
                PrintColored("  Transaction updated!", ConsoleColor.Green);
            else
                PrintColored("  Failed to update.", ConsoleColor.Red);
        }

        // ═══════════════════════════════════════
        //  DELETE TRANSACTION
        // ═══════════════════════════════════════

        static void DeleteTransaction()
        {
            var transactions = _service.GetAllTransactions();
            if (transactions.Count == 0)
            {
                PrintColored("\n  No transactions to delete.", ConsoleColor.Yellow);
                return;
            }

            PrintColored("\n  --- Delete Transaction ---", ConsoleColor.DarkRed);
            PrintTransactionList(transactions);

            Console.Write("\n  Enter number to delete (0 to cancel): ");
            if (!int.TryParse(Console.ReadLine()?.Trim(), out int idx) || idx < 0 || idx > transactions.Count)
            {
                PrintColored("  Invalid selection.", ConsoleColor.Red);
                return;
            }
            if (idx == 0) return;

            var target = transactions[idx - 1];
            if (_service.RemoveTransaction(target.Id))
                PrintColored("  Transaction deleted!", ConsoleColor.Green);
            else
                PrintColored("  Failed to delete.", ConsoleColor.Red);
        }

        // ═══════════════════════════════════════
        //  FILTER & SEARCH
        // ═══════════════════════════════════════

        static void FilterAndSearch()
        {
            PrintColored("\n  --- Filter & Search ---", ConsoleColor.DarkYellow);
            Console.WriteLine("  1. By Type (Income/Expense)");
            Console.WriteLine("  2. By Date Range");
            Console.WriteLine("  3. Search by Description");
            Console.WriteLine("  0. Back");
            Console.Write("\n  Select: ");

            string? choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    Console.Write("  Type (1=Income, 2=Expense): ");
                    string? tc = Console.ReadLine()?.Trim();
                    TransactionType ft = tc == "1" ? TransactionType.Income : TransactionType.Expense;
                    DisplayFilteredTransactions(_service.GetTransactionsByType(ft), ft + " Transactions");
                    break;

                case "2":
                    Console.Write("  Start date (yyyy-MM-dd): ");
                    if (!DateTime.TryParse(Console.ReadLine()?.Trim(), out DateTime from))
                    { PrintColored("  Invalid date.", ConsoleColor.Red); return; }
                    Console.Write("  End date (yyyy-MM-dd): ");
                    if (!DateTime.TryParse(Console.ReadLine()?.Trim(), out DateTime to))
                    { PrintColored("  Invalid date.", ConsoleColor.Red); return; }
                    DisplayFilteredTransactions(_service.GetTransactionsByDateRange(from, to.AddDays(1)),
                        $"Transactions {from:yyyy-MM-dd} to {to:yyyy-MM-dd}");
                    break;

                case "3":
                    Console.Write("  Search keyword: ");
                    string? keyword = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrWhiteSpace(keyword))
                        DisplayFilteredTransactions(_service.SearchByDescription(keyword), $"Search: \"{keyword}\"");
                    break;

                case "0": return;
                default: PrintColored("  Invalid option.", ConsoleColor.Red); break;
            }
        }

        // ═══════════════════════════════════════
        //  MONTHLY REPORT
        // ═══════════════════════════════════════

        static void MonthlyReport()
        {
            PrintColored("\n  --- Monthly Report ---", ConsoleColor.Cyan);
            Console.Write("  Year (default current): ");
            string? yearInput = Console.ReadLine()?.Trim();
            int year = string.IsNullOrEmpty(yearInput) ? DateTime.Now.Year : int.Parse(yearInput);

            Console.Write("  Month 1-12 (default current): ");
            string? monthInput = Console.ReadLine()?.Trim();
            int month = string.IsNullOrEmpty(monthInput) ? DateTime.Now.Month : int.Parse(monthInput);

            var transactions = _service.GetMonthTransactions(year, month);
            string monthName = new DateTime(year, month, 1).ToString("MMMM yyyy");

            decimal income = 0, expenses = 0;
            foreach (var t in transactions)
            {
                if (t.Type == TransactionType.Income) income += t.Amount;
                else expenses += t.Amount;
            }

            PrintColored($"\n  ╔══════════════════════════════════╗", ConsoleColor.Cyan);
            PrintColored($"  ║  Report: {monthName,-24}║", ConsoleColor.Cyan);
            PrintColored($"  ╠══════════════════════════════════╣", ConsoleColor.Cyan);
            PrintColored($"  ║  Transactions: {transactions.Count,-18}║", ConsoleColor.White);
            PrintColored($"  ║  Income:    +{income,14:F2}₼  ║", ConsoleColor.Green);
            PrintColored($"  ║  Expenses:  -{expenses,14:F2}₼  ║", ConsoleColor.Red);
            ConsoleColor balC = income - expenses >= 0 ? ConsoleColor.Green : ConsoleColor.Red;
            PrintColored($"  ║  Net:       {(income - expenses >= 0 ? "+" : "")}{income - expenses,14:F2}₼  ║", balC);
            PrintColored($"  ╚══════════════════════════════════╝", ConsoleColor.Cyan);

            if (transactions.Count > 0)
            {
                // Category breakdown
                var catTotals = new Dictionary<Category, decimal>();
                foreach (var t in transactions.Where(t => t.Type == TransactionType.Expense))
                {
                    if (!catTotals.ContainsKey(t.Category)) catTotals[t.Category] = 0;
                    catTotals[t.Category] += t.Amount;
                }

                if (catTotals.Count > 0)
                {
                    PrintColored("\n  Top Expenses:", ConsoleColor.Magenta);
                    foreach (var kvp in catTotals.OrderByDescending(x => x.Value).Take(5))
                    {
                        double pct = expenses > 0 ? (double)(kvp.Value / expenses * 100) : 0;
                        PrintColored($"    {kvp.Key,-16} {kvp.Value,10:F2}₼  ({pct:F1}%)", ConsoleColor.Red);
                    }
                }
            }
        }

        // ═══════════════════════════════════════
        //  BUDGET LIMITS
        // ═══════════════════════════════════════

        static void BudgetLimitsMenu()
        {
            PrintColored("\n  --- Budget Limits ---", ConsoleColor.DarkMagenta);
            Console.WriteLine("  1. View limits");
            Console.WriteLine("  2. Set limit");
            Console.WriteLine("  3. Remove limit");
            Console.WriteLine("  0. Back");
            Console.Write("\n  Select: ");

            string? choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    var limits = _service.GetAllBudgetLimits();
                    var expByCat = _service.GetExpensesByCategory();

                    if (limits.Count == 0)
                    {
                        PrintColored("  No budget limits set.", ConsoleColor.Yellow);
                        return;
                    }

                    PrintColored($"\n  {"Category",-16} {"Limit",10}    {"Spent",10}    Status", ConsoleColor.DarkGray);
                    PrintColored("  " + new string('─', 60), ConsoleColor.DarkGray);

                    foreach (var lim in limits)
                    {
                        decimal spent = expByCat.ContainsKey(lim.Key) ? expByCat[lim.Key] : 0;
                        double pct = (double)(spent / lim.Value * 100);
                        string status;
                        ConsoleColor c;

                        if (pct >= 100) { status = "⚠️  OVER!"; c = ConsoleColor.Red; }
                        else if (pct >= 80) { status = "⚡ Warning"; c = ConsoleColor.Yellow; }
                        else { status = "✅ OK"; c = ConsoleColor.Green; }

                        PrintColored($"  {lim.Key,-16} {lim.Value,10:F2}₼  {spent,10:F2}₼  {pct,5:F0}% {status}", c);
                    }
                    break;

                case "2":
                    Category[] expCats = { Category.Food, Category.Transport, Category.Housing, Category.Utilities,
                                           Category.Entertainment, Category.Healthcare, Category.Education,
                                           Category.Shopping, Category.OtherExpense };

                    Console.WriteLine("\n  Expense categories:");
                    for (int i = 0; i < expCats.Length; i++)
                        Console.WriteLine($"    {i + 1}. {expCats[i]}");

                    Console.Write("\n  Select category: ");
                    if (!int.TryParse(Console.ReadLine()?.Trim(), out int ci) || ci < 1 || ci > expCats.Length)
                    { PrintColored("  Invalid.", ConsoleColor.Red); return; }

                    Console.Write("  Limit amount: ");
                    if (!decimal.TryParse(Console.ReadLine()?.Trim(), out decimal lmt) || lmt <= 0)
                    { PrintColored("  Invalid amount.", ConsoleColor.Red); return; }

                    _service.SetBudgetLimit(expCats[ci - 1], lmt);
                    PrintColored($"  Limit set: {expCats[ci - 1]} = {lmt:F2}₼", ConsoleColor.Green);
                    break;

                case "3":
                    var allLimits = _service.GetAllBudgetLimits();
                    if (allLimits.Count == 0)
                    { PrintColored("  No limits to remove.", ConsoleColor.Yellow); return; }

                    var limitList = allLimits.Keys.ToList();
                    for (int i = 0; i < limitList.Count; i++)
                        Console.WriteLine($"    {i + 1}. {limitList[i]} ({allLimits[limitList[i]]:F2}₼)");

                    Console.Write("\n  Select to remove: ");
                    if (int.TryParse(Console.ReadLine()?.Trim(), out int ri) && ri >= 1 && ri <= limitList.Count)
                    {
                        _service.RemoveBudgetLimit(limitList[ri - 1]);
                        PrintColored("  Limit removed!", ConsoleColor.Green);
                    }
                    break;

                case "0": return;
            }
        }

        // ═══════════════════════════════════════
        //  EXPORT CSV
        // ═══════════════════════════════════════

        static void ExportCsv()
        {
            var transactions = _service.GetAllTransactions();
            if (transactions.Count == 0)
            {
                PrintColored("\n  No transactions to export.", ConsoleColor.Yellow);
                return;
            }

            string fileName = _service.ExportToCsv(transactions);
            PrintColored($"\n  Exported {transactions.Count} transactions to: {fileName}", ConsoleColor.Green);
        }

        // ═══════════════════════════════════════
        //  AI ADVISOR
        // ═══════════════════════════════════════

        static async Task AiAdvisorMenu()
        {
            if (_aiService == null)
            {
                string apiKey = AiAdvisorService.LoadApiKey();
                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    PrintColored("\n  No API key found. Enter your Groq API key:", ConsoleColor.Yellow);
                    Console.Write("  Key: ");
                    apiKey = Console.ReadLine()?.Trim() ?? "";
                    if (string.IsNullOrWhiteSpace(apiKey)) return;
                    AiAdvisorService.SaveApiKey(apiKey);
                }
                _aiService = new AiAdvisorService(apiKey);
            }

            bool inMenu = true;
            while (inMenu)
            {
                Console.WriteLine();
                PrintColored("  ╔════════════════════════════════════════════╗", ConsoleColor.Blue);
                PrintColored("  ║         🤖 AI Financial Advisor            ║", ConsoleColor.Blue);
                PrintColored("  ╠════════════════════════════════════════════╣", ConsoleColor.Blue);
                PrintColored("  ║  1. Ask a financial question               ║", ConsoleColor.Cyan);
                PrintColored("  ║  2. Get budget plan                        ║", ConsoleColor.Cyan);
                PrintColored("  ║  3. Get savings tips                       ║", ConsoleColor.Cyan);
                PrintColored("  ║  4. Spending analysis                      ║", ConsoleColor.Cyan);
                PrintColored("  ║  5. Reset API key                          ║", ConsoleColor.DarkGray);
                PrintColored("  ║  0. Back to main menu                      ║", ConsoleColor.Gray);
                PrintColored("  ╚════════════════════════════════════════════╝", ConsoleColor.Blue);
                Console.Write("\n  Select: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        Console.Write("\n  Your question: ");
                        string? q = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(q))
                        {
                            PrintColored("\n  Thinking...", ConsoleColor.DarkGray);
                            PrintColored("\n  " + await _aiService.AskAI(q, _service), ConsoleColor.White);
                        }
                        break;
                    case "2":
                        PrintColored("\n  Generating budget plan...", ConsoleColor.DarkGray);
                        PrintColored("\n  " + await _aiService.GetBudgetPlan(_service), ConsoleColor.White);
                        break;
                    case "3":
                        PrintColored("\n  Generating savings tips...", ConsoleColor.DarkGray);
                        PrintColored("\n  " + await _aiService.GetSavingsTips(_service), ConsoleColor.White);
                        break;
                    case "4":
                        PrintColored("\n  Analyzing spending...", ConsoleColor.DarkGray);
                        PrintColored("\n  " + await _aiService.GetAnalysis(_service), ConsoleColor.White);
                        break;
                    case "5":
                        Console.Write("\n  New Groq API key: ");
                        string? nk = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(nk))
                        {
                            AiAdvisorService.SaveApiKey(nk);
                            _aiService = new AiAdvisorService(nk);
                            PrintColored("  API key updated!", ConsoleColor.Green);
                        }
                        break;
                    case "0": inMenu = false; break;
                    default: PrintColored("  Invalid option.", ConsoleColor.Red); break;
                }
            }
        }

        // ═══════════════════════════════════════
        //  HELPERS
        // ═══════════════════════════════════════

        static Currency SelectCurrency()
        {
            Console.Write("  Currency (1=AZN  2=USD  3=EUR) [1]: ");
            string? input = Console.ReadLine()?.Trim();
            if (input == "2") return Currency.USD;
            if (input == "3") return Currency.EUR;
            return Currency.AZN;
        }

        static Category[] GetCategoriesForType(TransactionType type)
        {
            if (type == TransactionType.Income)
                return new[] { Category.Salary, Category.Freelance, Category.Investment, Category.Gift, Category.OtherIncome };
            else
                return new[] { Category.Food, Category.Transport, Category.Housing, Category.Utilities,
                               Category.Entertainment, Category.Healthcare, Category.Education, Category.Shopping, Category.OtherExpense };
        }

        static void CheckBudgetWarning(Category category)
        {
            var limits = _service.GetAllBudgetLimits();
            if (!limits.ContainsKey(category)) return;

            var expByCat = _service.GetExpensesByCategory();
            decimal spent = expByCat.ContainsKey(category) ? expByCat[category] : 0;
            decimal limit = limits[category];

            if (spent > limit)
                PrintColored($"\n  ⚠️  WARNING: {category} spending ({spent:F2}₼) exceeds limit ({limit:F2}₼)!", ConsoleColor.Red);
            else if (spent > limit * 0.8m)
                PrintColored($"\n  ⚡ HEADS UP: {category} at {spent:F2}₼ of {limit:F2}₼ limit ({(double)(spent / limit * 100):F0}%)", ConsoleColor.Yellow);
        }

        static void PrintTransactionList(List<Transaction> transactions)
        {
            for (int i = 0; i < transactions.Count; i++)
            {
                var t = transactions[i];
                ConsoleColor c = t.Type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red;
                string sign = t.Type == TransactionType.Income ? "+" : "-";
                PrintColored($"  {i + 1}. [{t.Date:yyyy-MM-dd}] {sign}{t.Amount:F2}{t.CurrencySymbol} | {t.Category} | {t.Description}", c);
            }
        }

        static void DisplayFilteredTransactions(List<Transaction> transactions, string title)
        {
            if (transactions.Count == 0)
            {
                PrintColored($"\n  No results for: {title}", ConsoleColor.Yellow);
                return;
            }

            PrintColored($"\n  --- {title} ---", ConsoleColor.Cyan);
            foreach (var t in transactions)
            {
                ConsoleColor c = t.Type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red;
                string sign = t.Type == TransactionType.Income ? "+" : "-";
                PrintColored($"  [{t.Date:yyyy-MM-dd}] {sign}{t.Amount:F2}{t.CurrencySymbol} | {t.Category,-16} | {t.Description}", c);
            }
            Console.WriteLine($"\n  Found: {transactions.Count} transaction(s)");
        }

        static void PrintColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}
