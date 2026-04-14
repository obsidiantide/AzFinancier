using Azfinancer.Models;
using Azfinancer.Services;

namespace Azfinancer
{
    internal class Program
    {
        static TransactionService _service = new();
        static AiAdvisorService? _aiService;

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "AzFinancier";

            ShowAsciiAnimation();

            Console.Clear();
            Print("\n  AzFinancier - Personal Finance Tracker", ConsoleColor.Cyan);
            Print($"  Transactions: {_service.GetTransactionCount()}  |  Balance: {_service.GetBalance():F2}₼ (AZN)\n", ConsoleColor.White);
            Print($"  {_service.GetCurrencyRateInfo()}", ConsoleColor.DarkGray);

            bool running = true;
            while (running)
            {
                ShowMenu();
                switch (Console.ReadLine()?.Trim())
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
                        Print("\n  Goodbye!\n", ConsoleColor.Cyan);
                        break;
                    default:
                        Print("  Invalid option.", ConsoleColor.Red);
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            Print("\n  === AzFinancier - Menu ===", ConsoleColor.DarkCyan);
            Print("   1. Add Income           7. Delete Transaction", ConsoleColor.White);
            Print("   2. Add Expense          8. Filter & Search", ConsoleColor.White);
            Print("   3. View Transactions    9. Monthly Report", ConsoleColor.White);
            Print("   4. View Balance        10. Budget Limits", ConsoleColor.White);
            Print("   5. Summary             11. Export to CSV", ConsoleColor.White);
            Print("   6. Edit Transaction    12. AI Advisor", ConsoleColor.White);
            Print("   0. Exit", ConsoleColor.Gray);
            Console.Write("\n  Select: ");
        }

        // ---- Add Transaction ----

        static void AddTransaction(TransactionType type)
        {
            string label = type == TransactionType.Income ? "INCOME" : "EXPENSE";
            ConsoleColor color = type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red;
            Print($"\n  --- Add {label} ---", color);

            var cats = GetCategories(type);
            for (int i = 0; i < cats.Length; i++)
                Console.WriteLine($"    {i + 1}. {cats[i]}");

            Console.Write("  Category: ");
            if (!int.TryParse(Console.ReadLine()?.Trim(), out int ci) || ci < 1 || ci > cats.Length)
            { Print("  Invalid. Cancelled.", ConsoleColor.Red); return; }

            Console.Write("  Amount: ");
            if (!decimal.TryParse(Console.ReadLine()?.Trim(), out decimal amount) || amount <= 0)
            { Print("  Invalid. Cancelled.", ConsoleColor.Red); return; }

            var currency = AskCurrency();

            Console.Write("  Description: ");
            string desc = Console.ReadLine()?.Trim() ?? "";

            var t = new Transaction(type, cats[ci - 1], amount, currency, desc);
            _service.AddTransaction(t);
            Print($"  {label} {amount:F2}{t.CurrencySymbol} added!", color);

            if (type == TransactionType.Expense)
                CheckBudgetWarning(cats[ci - 1]);

            Print("\n  Press any key to continue...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        // ---- View Transactions ----

        static void ViewTransactions()
        {
            var list = _service.GetAllTransactions();
            if (list.Count == 0) { Print("\n  No transactions.", ConsoleColor.Yellow); return; }

            Print("\n  --- All Transactions ---", ConsoleColor.Cyan);
            Print($"  {_service.GetCurrencyRateInfo()}", ConsoleColor.DarkGray);
            Print("", ConsoleColor.White);
            for (int i = 0; i < list.Count; i++)
            {
                var t = list[i];
                string sign = t.Type == TransactionType.Income ? "+" : "-";
                var c = t.Type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red;
                decimal aznAmount = _service.ConvertToAzn(t.Amount, t.Currency);
                string aznInfo = t.Currency != Currency.AZN ? $" ({sign}{aznAmount:F2}₼)" : "";
                Print($"  {i + 1}. [{t.Date:yyyy-MM-dd}] {sign}{t.Amount:F2}{t.CurrencySymbol}{aznInfo,-12} {t.Category,-15} {t.Description}", c);
            }
            Console.WriteLine($"  Total: {list.Count}");
            Print("\n  Press any key to continue...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        // ---- Balance ----

        static void ViewBalance()
        {
            decimal income = _service.GetTotalIncome();
            decimal expenses = _service.GetTotalExpenses();
            decimal balance = income - expenses;

            Print("\n  --- Balance (in AZN) ---", ConsoleColor.Cyan);
            Print($"  {_service.GetCurrencyRateInfo()}", ConsoleColor.DarkGray);
            Print("", ConsoleColor.White);
            Print($"  Income:   +{income:F2}₼", ConsoleColor.Green);
            Print($"  Expenses: -{expenses:F2}₼", ConsoleColor.Red);
            Print($"  Balance:  {(balance >= 0 ? "+" : "")}{balance:F2}₼", balance >= 0 ? ConsoleColor.Green : ConsoleColor.Red);
            Print("\n  Press any key to continue...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        // ---- Summary ----

        static void ViewSummary()
        {
            var limits = _service.GetAllBudgetLimits();

            Print("\n  --- Expenses by Category (in AZN) ---", ConsoleColor.Magenta);
            var expByCat = _service.GetExpensesByCategory();
            decimal totalExp = _service.GetTotalExpenses();

            if (expByCat.Count == 0)
                Print("  No expenses yet.", ConsoleColor.Yellow);
            else
                foreach (var kvp in expByCat.OrderByDescending(x => x.Value))
                {
                    double pct = totalExp > 0 ? (double)(kvp.Value / totalExp * 100) : 0;
                    string bar = new string('█', (int)(pct / 2));
                    string warn = limits.ContainsKey(kvp.Key) && kvp.Value > limits[kvp.Key] ? " OVER LIMIT!" : "";
                    Print($"  {kvp.Key,-15} {kvp.Value,10:F2}₼  {pct,5:F1}%  {bar}{warn}", ConsoleColor.Red);
                }

            Print("\n  --- Income by Category (in AZN) ---", ConsoleColor.Green);
            var incByCat = _service.GetIncomeByCategory();
            decimal totalInc = _service.GetTotalIncome();

            if (incByCat.Count == 0)
                Print("  No income yet.", ConsoleColor.Yellow);
            else
                foreach (var kvp in incByCat.OrderByDescending(x => x.Value))
                {
                    double pct = totalInc > 0 ? (double)(kvp.Value / totalInc * 100) : 0;
                    string bar = new string('█', (int)(pct / 2));
                    Print($"  {kvp.Key,-15} {kvp.Value,10:F2}₼  {pct,5:F1}%  {bar}", ConsoleColor.Green);
                }
            Print("\n  Press any key to continue...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        // ---- Edit ----

        static void EditTransaction()
        {
            var list = _service.GetAllTransactions();
            if (list.Count == 0) { Print("\n  No transactions.", ConsoleColor.Yellow); return; }

            Print("\n  --- Edit Transaction ---", ConsoleColor.White);
            ShowList(list);

            Console.Write("  Number (0=cancel): ");
            if (!int.TryParse(Console.ReadLine()?.Trim(), out int idx) || idx < 0 || idx > list.Count)
            { Print("  Invalid.", ConsoleColor.Red); return; }
            if (idx == 0) return;

            var t = list[idx - 1];
            Print($"  Current: {t}", ConsoleColor.DarkGray);

            var cats = GetCategories(t.Type);
            for (int i = 0; i < cats.Length; i++)
                Console.WriteLine($"    {i + 1}. {cats[i]}");

            Console.Write($"  Category [{t.Category}]: ");
            string? catIn = Console.ReadLine()?.Trim();
            Category newCat = t.Category;
            if (!string.IsNullOrEmpty(catIn) && int.TryParse(catIn, out int ci) && ci >= 1 && ci <= cats.Length)
                newCat = cats[ci - 1];

            Console.Write($"  Amount [{t.Amount:F2}]: ");
            string? amtIn = Console.ReadLine()?.Trim();
            decimal newAmt = t.Amount;
            if (!string.IsNullOrEmpty(amtIn) && decimal.TryParse(amtIn, out decimal a) && a > 0)
                newAmt = a;

            Console.Write($"  Currency [{t.Currency}] (1=AZN 2=USD 3=EUR): ");
            string? curIn = Console.ReadLine()?.Trim();
            Currency newCur = t.Currency;
            if (curIn == "1") newCur = Currency.AZN;
            else if (curIn == "2") newCur = Currency.USD;
            else if (curIn == "3") newCur = Currency.EUR;

            Console.Write($"  Description [{t.Description}]: ");
            string? descIn = Console.ReadLine()?.Trim();
            string newDesc = string.IsNullOrEmpty(descIn) ? t.Description : descIn;

            if (_service.UpdateTransaction(t.Id, newCat, newAmt, newCur, newDesc))
                Print("  Updated!", ConsoleColor.Green);
            else
                Print("  Failed.", ConsoleColor.Red);
            Print("\n  Press any key to continue...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        // ---- Delete ----

        static void DeleteTransaction()
        {
            var list = _service.GetAllTransactions();
            if (list.Count == 0) { Print("\n  No transactions.", ConsoleColor.Yellow); return; }

            Print("\n  --- Delete Transaction ---", ConsoleColor.DarkRed);
            ShowList(list);

            Console.Write("  Number (0=cancel): ");
            if (!int.TryParse(Console.ReadLine()?.Trim(), out int idx) || idx < 0 || idx > list.Count)
            { Print("  Invalid.", ConsoleColor.Red); return; }
            if (idx == 0) return;

            if (_service.RemoveTransaction(list[idx - 1].Id))
                Print("  Deleted!", ConsoleColor.Green);
            else
                Print("  Failed.", ConsoleColor.Red);
            Print("\n  Press any key to continue...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        // ---- Filter & Search ----

        static void FilterAndSearch()
        {
            Print("\n  --- Filter & Search ---", ConsoleColor.DarkYellow);
            Console.WriteLine("  1. By Type   2. By Date   3. By Keyword   0. Back");
            Console.Write("  Select: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    Console.Write("  1=Income, 2=Expense: ");
                    var type = Console.ReadLine()?.Trim() == "1" ? TransactionType.Income : TransactionType.Expense;
                    ShowFiltered(_service.GetTransactionsByType(type), type + " Transactions");
                    break;
                case "2":
                    Console.Write("  From (yyyy-MM-dd): ");
                    if (!DateTime.TryParse(Console.ReadLine()?.Trim(), out var from)) { Print("  Invalid.", ConsoleColor.Red); return; }
                    Console.Write("  To (yyyy-MM-dd): ");
                    if (!DateTime.TryParse(Console.ReadLine()?.Trim(), out var to)) { Print("  Invalid.", ConsoleColor.Red); return; }
                    ShowFiltered(_service.GetTransactionsByDateRange(from, to.AddDays(1)), $"{from:yyyy-MM-dd} to {to:yyyy-MM-dd}");
                    break;
                case "3":
                    Console.Write("  Keyword: ");
                    string? kw = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrWhiteSpace(kw))
                        ShowFiltered(_service.SearchByDescription(kw), $"Search: \"{kw}\"");
                    break;
            }
        }

        // ---- Monthly Report ----

        static void MonthlyReport()
        {
            Print("\n  --- Monthly Report (in AZN) ---", ConsoleColor.Cyan);
            Print($"  {_service.GetCurrencyRateInfo()}", ConsoleColor.DarkGray);

            Console.Write("  Year (Enter=current): ");
            string? yIn = Console.ReadLine()?.Trim();
            int year = string.IsNullOrEmpty(yIn) ? DateTime.Now.Year : int.Parse(yIn);

            Console.Write("  Month 1-12 (Enter=current): ");
            string? mIn = Console.ReadLine()?.Trim();
            int month = string.IsNullOrEmpty(mIn) ? DateTime.Now.Month : int.Parse(mIn);

            var list = _service.GetMonthTransactions(year, month);
            string name = new DateTime(year, month, 1).ToString("MMMM yyyy");

            decimal inc = 0, exp = 0;
            foreach (var t in list)
            {
                decimal aznAmount = _service.ConvertToAzn(t.Amount, t.Currency);
                if (t.Type == TransactionType.Income) inc += aznAmount;
                else exp += aznAmount;
            }

            Print($"\n  {name}", ConsoleColor.Cyan);
            Print($"  Transactions: {list.Count}", ConsoleColor.White);
            Print($"  Income:   +{inc:F2}₼", ConsoleColor.Green);
            Print($"  Expenses: -{exp:F2}₼", ConsoleColor.Red);
            Print($"  Net:      {(inc - exp >= 0 ? "+" : "")}{inc - exp:F2}₼", inc >= exp ? ConsoleColor.Green : ConsoleColor.Red);

            // Top expense categories
            var cats = new Dictionary<Category, decimal>();
            foreach (var t in list.Where(t => t.Type == TransactionType.Expense))
            {
                decimal aznAmount = _service.ConvertToAzn(t.Amount, t.Currency);
                if (!cats.ContainsKey(t.Category)) cats[t.Category] = 0;
                cats[t.Category] += aznAmount;
            }
            if (cats.Count > 0)
            {
                Print("\n  Top Expenses:", ConsoleColor.Magenta);
                foreach (var kvp in cats.OrderByDescending(x => x.Value).Take(5))
                    Print($"    {kvp.Key,-15} {kvp.Value,10:F2}₼", ConsoleColor.Red);
            }
            Print("\n  Press any key to continue...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        // ---- Budget Limits ----

        static void BudgetLimitsMenu()
        {
            Print("\n  --- Budget Limits (in AZN) ---", ConsoleColor.DarkMagenta);
            Print($"  {_service.GetCurrencyRateInfo()}", ConsoleColor.DarkGray);
            Console.WriteLine("  1. View   2. Set   3. Remove   0. Back");
            Console.Write("  Select: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    var limits = _service.GetAllBudgetLimits();
                    var spent = _service.GetExpensesByCategory();
                    if (limits.Count == 0) { Print("  No limits set.", ConsoleColor.Yellow); return; }

                    foreach (var lim in limits)
                    {
                        decimal s = spent.ContainsKey(lim.Key) ? spent[lim.Key] : 0;
                        double pct = (double)(s / lim.Value * 100);
                        string status = pct >= 100 ? "OVER!" : pct >= 80 ? "Warning" : "OK";
                        var c = pct >= 100 ? ConsoleColor.Red : pct >= 80 ? ConsoleColor.Yellow : ConsoleColor.Green;
                        Print($"  {lim.Key,-15} Limit: {lim.Value:F2}₼  Spent: {s:F2}₼  ({pct:F0}%) {status}", c);
                    }
                    break;

                case "2":
                    var expCats = GetCategories(TransactionType.Expense);
                    for (int i = 0; i < expCats.Length; i++)
                        Console.WriteLine($"    {i + 1}. {expCats[i]}");

                    Console.Write("  Category: ");
                    if (!int.TryParse(Console.ReadLine()?.Trim(), out int ci) || ci < 1 || ci > expCats.Length)
                    { Print("  Invalid.", ConsoleColor.Red); return; }

                    Console.Write("  Limit: ");
                    if (!decimal.TryParse(Console.ReadLine()?.Trim(), out decimal lmt) || lmt <= 0)
                    { Print("  Invalid.", ConsoleColor.Red); return; }

                    _service.SetBudgetLimit(expCats[ci - 1], lmt);
                    Print($"  Limit set: {expCats[ci - 1]} = {lmt:F2}₼", ConsoleColor.Green);
                    break;

                case "3":
                    var all = _service.GetAllBudgetLimits();
                    if (all.Count == 0) { Print("  No limits.", ConsoleColor.Yellow); return; }

                    var keys = all.Keys.ToList();
                    for (int i = 0; i < keys.Count; i++)
                        Console.WriteLine($"    {i + 1}. {keys[i]} ({all[keys[i]]:F2}₼)");

                    Console.Write("  Remove: ");
                    if (int.TryParse(Console.ReadLine()?.Trim(), out int ri) && ri >= 1 && ri <= keys.Count)
                    {
                        _service.RemoveBudgetLimit(keys[ri - 1]);
                        Print("  Removed!", ConsoleColor.Green);
                    }
                    break;
            }
            Print("\n  Press any key to continue...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        // ---- Export CSV ----

        static void ExportCsv()
        {
            var list = _service.GetAllTransactions();
            if (list.Count == 0) { Print("\n  No transactions.", ConsoleColor.Yellow); return; }
            Print($"  Exported to: {_service.ExportToCsv(list)}", ConsoleColor.Green);
            Print("\n  Press any key to continue...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        // ---- AI Advisor ----

        static async Task AiAdvisorMenu()
        {
            if (_aiService == null)
            {
                string key = AiAdvisorService.LoadApiKey();
                if (string.IsNullOrWhiteSpace(key))
                {
                    Console.Write("\n  Enter Groq API key: ");
                    key = Console.ReadLine()?.Trim() ?? "";
                    if (string.IsNullOrWhiteSpace(key)) return;
                    AiAdvisorService.SaveApiKey(key);
                }
                _aiService = new AiAdvisorService(key);
            }

            bool inMenu = true;
            while (inMenu)
            {
                Print("\n  --- AI Advisor ---", ConsoleColor.Blue);
                Console.WriteLine("  1. Ask question  2. Budget plan  3. Savings tips  4. Analysis  5. Reset key  0. Back");
                Console.Write("  Select: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        Console.Write("  Question: ");
                        string? q = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(q))
                        {
                            Print("  Thinking...", ConsoleColor.DarkGray);
                            Print("  " + await _aiService.AskAI(q, _service), ConsoleColor.White);
                        }
                        break;
                    case "2":
                        Print("  Loading...", ConsoleColor.DarkGray);
                        Print("  " + await _aiService.GetBudgetPlan(_service), ConsoleColor.White);
                        break;
                    case "3":
                        Print("  Loading...", ConsoleColor.DarkGray);
                        Print("  " + await _aiService.GetSavingsTips(_service), ConsoleColor.White);
                        break;
                    case "4":
                        Print("  Loading...", ConsoleColor.DarkGray);
                        Print("  " + await _aiService.GetAnalysis(_service), ConsoleColor.White);
                        break;
                    case "5":
                        Console.Write("  New key: ");
                        string? nk = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(nk))
                        {
                            AiAdvisorService.SaveApiKey(nk);
                            _aiService = new AiAdvisorService(nk);
                            Print("  Key updated!", ConsoleColor.Green);
                        }
                        break;
                    case "0": inMenu = false; break;
                }
            }
        }

        // ---- Helpers ----

        static Currency AskCurrency()
        {
            Console.Write("  Currency (1=AZN 2=USD 3=EUR) [1]: ");
            string? input = Console.ReadLine()?.Trim();
            if (input == "2") return Currency.USD;
            if (input == "3") return Currency.EUR;
            return Currency.AZN;
        }

        static Category[] GetCategories(TransactionType type)
        {
            if (type == TransactionType.Income)
                return new[] { Category.Salary, Category.Freelance, Category.Investment, Category.Gift, Category.OtherIncome };
            return new[] { Category.Food, Category.Transport, Category.Housing, Category.Utilities,
                           Category.Entertainment, Category.Healthcare, Category.Education, Category.Shopping, Category.OtherExpense };
        }

        static void CheckBudgetWarning(Category cat)
        {
            var limits = _service.GetAllBudgetLimits();
            if (!limits.ContainsKey(cat)) return;

            var expByCat = _service.GetExpensesByCategory();
            decimal spent = expByCat.ContainsKey(cat) ? expByCat[cat] : 0;
            decimal limit = limits[cat];

            if (spent > limit)
                Print($"  WARNING: {cat} ({spent:F2}₼) exceeds limit ({limit:F2}₼)!", ConsoleColor.Red);
            else if (spent > limit * 0.8m)
                Print($"  Note: {cat} at {(double)(spent / limit * 100):F0}% of limit", ConsoleColor.Yellow);
        }

        static void ShowList(List<Transaction> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                var t = list[i];
                string sign = t.Type == TransactionType.Income ? "+" : "-";
                var c = t.Type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red;
                decimal aznAmount = _service.ConvertToAzn(t.Amount, t.Currency);
                string aznInfo = t.Currency != Currency.AZN ? $" ({sign}{aznAmount:F2}₼)" : "";
                Print($"  {i + 1}. [{t.Date:yyyy-MM-dd}] {sign}{t.Amount:F2}{t.CurrencySymbol}{aznInfo,-10} | {t.Category} | {t.Description}", c);
            }
        }

        static void ShowFiltered(List<Transaction> list, string title)
        {
            if (list.Count == 0) { Print($"  No results: {title}", ConsoleColor.Yellow); return; }
            Print($"\n  --- {title} ---", ConsoleColor.Cyan);
            ShowList(list);
            Console.WriteLine($"  Found: {list.Count}");
            Print("\n  Press any key to continue...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        // ---- ASCII Animation ----

        static void ShowAsciiAnimation()
        {
            Console.Clear();
            Console.CursorVisible = false;

            // Center screen
            int centerY = Console.WindowHeight / 2;
            int centerX = Console.WindowWidth / 2;

            // Animate AzFinancier letter by letter with colors
            string title = "AzFinancier";
            ConsoleColor[] titleColors = new[]
            {
                ConsoleColor.Cyan, ConsoleColor.DarkCyan, ConsoleColor.Blue,
                ConsoleColor.DarkBlue, ConsoleColor.Magenta, ConsoleColor.DarkMagenta,
                ConsoleColor.Red, ConsoleColor.DarkRed, ConsoleColor.Yellow,
                ConsoleColor.DarkYellow, ConsoleColor.Green
            };

            // Typewriter effect for title
            int titleX = centerX - title.Length / 2;
            for (int i = 0; i < title.Length; i++)
            {
                Console.SetCursorPosition(titleX + i, centerY - 2);
                Console.ForegroundColor = titleColors[i % titleColors.Length];
                Console.Write(title[i]);
                Thread.Sleep(40);
            }

            // Glow pulse around title
            for (int pulse = 0; pulse < 4; pulse++)
            {
                Console.SetCursorPosition(titleX, centerY - 2);
                Console.ForegroundColor = pulse % 2 == 0 ? ConsoleColor.White : ConsoleColor.Cyan;
                Console.Write(title);
                Thread.Sleep(100);
            }

            // Subtitle fades in
            string subtitle = "Personal Finance Tracker";
            int subX = centerX - subtitle.Length / 2;
            Console.SetCursorPosition(subX, centerY);
            Console.ForegroundColor = ConsoleColor.Green;
            foreach (char c in subtitle)
            {
                Console.Write(c);
                Thread.Sleep(25);
            }

            // Version line
            string version = "v1.0";
            Console.SetCursorPosition(centerX - version.Length / 2, centerY + 1);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(version);

            // Decorative line
            Console.SetCursorPosition(centerX - 15, centerY + 3);
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write("------------------------------");

            // Press any key with bouncing animation
            string prompt = ">>> Press any key to start <<<";
            int promptX = centerX - prompt.Length / 2;
            int colorIdx = 0;

            while (!Console.KeyAvailable)
            {
                Console.SetCursorPosition(promptX, centerY + 5);
                Console.ForegroundColor = titleColors[colorIdx % titleColors.Length];
                Console.Write(prompt);
                colorIdx++;
                Thread.Sleep(60);
                if (Console.KeyAvailable) break;
            }

            Console.ReadKey(true);
            Console.CursorVisible = true;

            // Fade out effect - clear from center outward
            for (int r = 0; r < 8; r++)
            {
                if (centerY - 2 + r < Console.WindowHeight)
                {
                    Console.SetCursorPosition(0, centerY - 2 + r);
                    Console.Write(new string(' ', Console.WindowWidth));
                }
                if (centerY - 2 - r >= 0)
                {
                    Console.SetCursorPosition(0, centerY - 2 - r);
                    Console.Write(new string(' ', Console.WindowWidth));
                }
                Thread.Sleep(30);
            }
        }

        static void Print(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}
