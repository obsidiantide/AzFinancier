using Azfinancer.Models;
using Azfinancer.Services;

namespace Azfinancer
{
    internal class Program
    {
        static TransactionService _service = new();
        static AiAdvisorService? _aiService;
        static CurrencyTrackerService _currencyTracker = new();
        static AuthService _authService = new();

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "AzFinancier";

            ShowCodeAcademy3D();
            ShowAsciiAnimation();

            // Show login/register screen
            if (!await ShowAuthMenu())
            {
                return; // Exit if user cancelled
            }

            Console.Clear();
            Print("\n  AzFinancier - Personal Finance Tracker", ConsoleColor.Cyan);
            if (_authService.CurrentUser != null)
            {
                Print($"  Welcome, {_authService.CurrentUser.Username}!", ConsoleColor.Green);
            }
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
                    case "3": QuickTemplateMenu(); break;
                    case "4": ViewTransactions(); break;
                    case "5": EditDeleteMenu(); break;
                    case "6": FilterAndSearch(); break;
                    case "7": Dashboard(); break;
                    case "8": MonthlyReport(); break;
                    case "9": TrendCharts(); break;
                    case "10": BudgetLimitsMenu(); break;
                    case "11": ExportCsv(); break;
                    case "12": ImportCsv(); break;
                    case "13": SavingsGoalsMenu(); break;
                    case "14": await AiAdvisorMenu(); break;
                    case "15": await CurrencyTrackerMenu(); break;
                    case "16": DataManagementMenu(); break;
                    case "99":
                        _authService.Logout();
                        running = await ShowAuthMenu();
                        if (!running) return;
                        break;
                    case "0":
                        running = false;
                        ShowExitAnimation();
                        break;
                    default:
                        Print("  Invalid option. Press any key...", ConsoleColor.Red);
                        Console.ReadKey(true);
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            string userText = _authService.CurrentUser != null ? $"  ({_authService.CurrentUser.Username})  " : "";
            DrawPanel($"  MAIN MENU{userText}", ConsoleColor.Cyan);

            // Transaction column
            PrintColored("  [ TRANSACTIONS ]", ConsoleColor.Yellow, true);
            PrintMenuItem("1", "  Add Income", ConsoleColor.Green);
            PrintMenuItem("2", "  Add Expense", ConsoleColor.Red);
            PrintMenuItem("3", "  Quick Template", ConsoleColor.Magenta);
            PrintMenuItem("4", "  View All", ConsoleColor.White);
            PrintMenuItem("5", "  Edit / Delete", ConsoleColor.White);
            PrintMenuItem("6", "  Filter & Search", ConsoleColor.White);

            Console.WriteLine();
            PrintColored("  [ ANALYTICS ]", ConsoleColor.Yellow, true);
            PrintMenuItem("7", "  Dashboard", ConsoleColor.Cyan);
            PrintMenuItem("8", "  Monthly Report", ConsoleColor.White);
            PrintMenuItem("9", "  Trend Charts", ConsoleColor.White);
            PrintMenuItem("10", "  Budget Limits", ConsoleColor.White);

            Console.WriteLine();
            PrintColored("  [ TOOLS ]", ConsoleColor.Yellow, true);
            PrintMenuItem("11", "  Export CSV", ConsoleColor.Green);
            PrintMenuItem("12", "  Import CSV", ConsoleColor.Green);
            PrintMenuItem("13", "  Savings Goals", ConsoleColor.Green);
            PrintMenuItem("14", "  AI Advisor", ConsoleColor.Blue);
            PrintMenuItem("15", "  Currency Tracker", ConsoleColor.DarkCyan);

            Console.WriteLine();
            PrintColored("  [ ADVANCED ]", ConsoleColor.Yellow, true);
            PrintMenuItem("16", "  Data Management", ConsoleColor.DarkYellow);

            Console.WriteLine();
            PrintMenuItem("99", "  Logout", ConsoleColor.Magenta);
            PrintMenuItem("0", "  Exit", ConsoleColor.Gray);
            DrawLine(ConsoleColor.DarkGray);
            Console.Write("  Select option: ");
        }

        static void PrintMenuItem(string number, string text, ConsoleColor color)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"  [{number}] ");
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        static void PrintColored(string text, ConsoleColor color, bool underline = false)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            if (underline)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("  " + new string('-', text.Length - 2));
            }
            Console.ResetColor();
        }

        static void DrawPanel(string title, ConsoleColor color)
        {
            int width = 50;
            Console.WriteLine();
            Console.ForegroundColor = color;
            Console.WriteLine("  +" + new string('=', width) + "+");
            Console.Write("  |");
            int padding = (width - title.Length) / 2;
            Console.Write(new string(' ', padding));
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(title);
            Console.ForegroundColor = color;
            Console.WriteLine(new string(' ', width - padding - title.Length) + "|");
            Console.WriteLine("  +" + new string('=', width) + "+");
            Console.ResetColor();
        }

        static void DrawLine(ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine("  " + new string('-', 52));
            Console.ResetColor();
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

        // ---- 3D Rotating AzFinancier Animation ----

        static void ShowAsciiAnimation()
        {
            Console.Clear();
            Console.CursorVisible = false;

            // 3D AzFinancier layers for rotation effect
            string[][] rotationFrames = new string[][]
            {
                // Frame 0: Center
                new string[]
                {
                    @"    █████╗ ███████╗███████╗██╗███╗   ██╗ █████╗ ███╗   ██╗ ██████╗███████╗██████╗ ",
                    @"   ██╔══██╗╚══███╔╝██╔════╝██║████╗  ██║██╔══██╗████╗  ██║██╔════╝██╔════╝██╔══██╗",
                    @"   ███████║  ███╔╝ █████╗  ██║██╔██╗ ██║███████║██╔██╗ ██║██║     █████╗  ██████╔╝",
                    @"   ██╔══██║ ███╔╝  ██╔══╝  ██║██║╚██╗██║██╔══██║██║╚██╗██║██║     ██╔══╝  ██╔══██╗",
                    @"   ██║  ██║███████╗██║     ██║██║ ╚████║██║  ██║██║ ╚████║╚██████╗███████╗██║  ██║",
                    @"   ╚═╝  ╚═╝╚══════╝╚═╝     ╚═╝╚═╝  ╚═══╝╚═╝  ╚═╝╚═╝  ╚═══╝ ╚═════╝╚══════╝╚═╝  ╚═╝"
                },
                // Frame 1: Slight right
                new string[]
                {
                    @"     █████╗ ███████╗███████╗██╗███╗   ██╗ █████╗ ███╗   ██╗ ██████╗███████╗██████╗",
                    @"    ██╔══██╗╚══███╔╝██╔════╝██║████╗  ██║██╔══██╗████╗  ██║██╔════╝██╔════╝██╔══██",
                    @"    ███████║  ███╔╝ █████╗  ██║██╔██╗ ██║███████║██╔██╗ ██║██║     █████╗  ██████╔",
                    @"    ██╔══██║ ███╔╝  ██╔══╝  ██║██║╚██╗██║██╔══██║██║╚██╗██║██║     ██╔══╝  ██╔══██",
                    @"    ██║  ██║███████╗██║     ██║██║ ╚████║██║  ██║██║ ╚████║╚██████╗███████╗██║  ██║",
                    @"    ╚═╝  ╚═╝╚══════╝╚═╝     ╚═╝╚═╝  ╚═══╝╚═╝  ╚═╝╚═╝  ╚═══╝ ╚═════╝╚══════╝╚═╝  ╚═"
                },
                // Frame 2: More right
                new string[]
                {
                    @"      █████╗ ███████╗███████╗██╗███╗   ██╗ █████╗ ███╗   ██╗ ██████╗███████╗██████",
                    @"     ██╔══██╗╚══███╔╝██╔════╝██║████╗  ██║██╔══██╗████╗  ██║██╔════╝██╔════╝██╔══█",
                    @"     ███████║  ███╔╝ █████╗  ██║██╔██╗ ██║███████║██╔██╗ ██║██║     █████╗  ██████",
                    @"     ██╔══██║ ███╔╝  ██╔══╝  ██║██║╚██╗██║██╔══██║██║╚██╗██║██║     ██╔══╝  ██╔══█",
                    @"     ██║  ██║███████╗██║     ██║██║ ╚████║██║  ██║██║ ╚████║╚██████╗███████╗██║  █",
                    @"     ╚═╝  ╚═╝╚══════╝╚═╝     ╚═╝╚═╝  ╚═══╝╚═╝  ╚═╝╚═╝  ╚═══╝ ╚═════╝╚══════╝╚═╝  ╚"
                },
                // Frame 3: Back to center
                new string[]
                {
                    @"    █████╗ ███████╗███████╗██╗███╗   ██╗ █████╗ ███╗   ██╗ ██████╗███████╗██████╗ ",
                    @"   ██╔══██╗╚══███╔╝██╔════╝██║████╗  ██║██╔══██╗████╗  ██║██╔════╝██╔════╝██╔══██╗",
                    @"   ███████║  ███╔╝ █████╗  ██║██╔██╗ ██║███████║██╔██╗ ██║██║     █████╗  ██████╔╝",
                    @"   ██╔══██║ ███╔╝  ██╔══╝  ██║██║╚██╗██║██╔══██║██║╚██╗██║██║     ██╔══╝  ██╔══██╗",
                    @"   ██║  ██║███████╗██║     ██║██║ ╚████║██║  ██║██║ ╚████║╚██████╗███████╗██║  ██║",
                    @"   ╚═╝  ╚═╝╚══════╝╚═╝     ╚═╝╚═╝  ╚═══╝╚═╝  ╚═╝╚═╝  ╚═══╝ ╚═════╝╚══════╝╚═╝  ╚═╝"
                },
                // Frame 4: Slight left
                new string[]
                {
                    @"   █████╗ ███████╗███████╗██╗███╗   ██╗ █████╗ ███╗   ██╗ ██████╗███████╗██████╗  ",
                    @"  ██╔══██╗╚══███╔╝██╔════╝██║████╗  ██║██╔══██╗████╗  ██║██╔════╝██╔════╝██╔══██╗ ",
                    @"  ███████║  ███╔╝ █████╗  ██║██╔██╗ ██║███████║██╔██╗ ██║██║     █████╗  ██████╔╝ ",
                    @"  ██╔══██║ ███╔╝  ██╔══╝  ██║██║╚██╗██║██╔══██║██║╚██╗██║██║     ██╔══╝  ██╔══██╗ ",
                    @"  ██║  ██║███████╗██║     ██║██║ ╚████║██║  ██║██║ ╚████║╚██████╗███████╗██║  ██║ ",
                    @"  ╚═╝  ╚═╝╚══════╝╚═╝     ╚═╝╚═╝  ╚═══╝╚═╝  ╚═╝╚═╝  ╚═══╝ ╚═════╝╚══════╝╚═╝  ╚═╝ "
                },
                // Frame 5: More left
                new string[]
                {
                    @"  █████╗ ███████╗███████╗██╗███╗   ██╗ █████╗ ███╗   ██╗ ██████╗███████╗██████╗   ",
                    @" ██╔══██╗╚══███╔╝██╔════╝██║████╗  ██║██╔══██╗████╗  ██║██╔════╝██╔════╝██╔══██╗  ",
                    @" ███████║  ███╔╝ █████╗  ██║██╔██╗ ██║███████║██╔██╗ ██║██║     █████╗  ██████╔╝  ",
                    @" ██╔══██║ ███╔╝  ██╔══╝  ██║██║╚██╗██║██╔══██║██║╚██╗██║██║     ██╔══╝  ██╔══██╗  ",
                    @" ██║  ██║███████╗██║     ██║██║ ╚████║██║  ██║██║ ╚████║╚██████╗███████╗██║  ██║  ",
                    @" ╚═╝  ╚═╝╚══════╝╚═╝     ╚═╝╚═╝  ╚═══╝╚═╝  ╚═╝╚═╝  ╚═══╝ ╚═════╝╚══════╝╚═╝  ╚═╝  "
                }
            };

            ConsoleColor[] frameColors = new[]
            {
                ConsoleColor.Cyan,
                ConsoleColor.DarkCyan,
                ConsoleColor.Blue,
                ConsoleColor.Cyan,
                ConsoleColor.DarkCyan,
                ConsoleColor.Blue
            };

            int centerX = Console.WindowWidth / 2;
            int centerY = Console.WindowHeight / 2 - 6;
            int frameWidth = rotationFrames[0][0].Length;
            int startX = centerX - frameWidth / 2;

            // Infinite rotation until key press
            int frame = 0;
            while (!Console.KeyAvailable)
            {
                // Clear previous frame
                for (int i = 0; i < 8; i++)
                {
                    Console.SetCursorPosition(0, centerY + i);
                    Console.Write(new string(' ', Console.WindowWidth));
                }

                // Draw current frame with 3D depth effect
                var currentFrame = rotationFrames[frame];
                ConsoleColor color = frameColors[frame];

                // Draw shadow layers for 3D effect
                for (int layer = 2; layer >= 0; layer--)
                {
                    Console.ForegroundColor = layer == 0 ? color : ConsoleColor.DarkGray;
                    int offsetX = layer;
                    int offsetY = layer;

                    for (int i = 0; i < currentFrame.Length; i++)
                    {
                        Console.SetCursorPosition(startX + offsetX, centerY + i + offsetY);
                        Console.Write(currentFrame[i]);
                    }
                }

                // Subtitle
                string subtitle = "Personal Finance Tracker";
                Console.SetCursorPosition(centerX - subtitle.Length / 2, centerY + 8);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(subtitle);

                // Press any key prompt
                string prompt = ">>> Press any key to start <<<";
                Console.SetCursorPosition(centerX - prompt.Length / 2, centerY + 10);
                Console.ForegroundColor = frame % 2 == 0 ? ConsoleColor.Yellow : ConsoleColor.DarkYellow;
                Console.Write(prompt);

                // Next frame
                frame = (frame + 1) % rotationFrames.Length;
                Thread.Sleep(120);
            }

            Console.ReadKey(true);
            Console.CursorVisible = true;

            // Fade out
            for (int r = 0; r < 12; r++)
            {
                if (centerY + r < Console.WindowHeight)
                {
                    Console.SetCursorPosition(0, centerY + r);
                    Console.Write(new string(' ', Console.WindowWidth));
                }
            }
        }

        // ---- CodeAcademy 3D Animation ----

        static void ShowCodeAcademy3D()
        {
            Console.Clear();
            Console.CursorVisible = false;

            int centerX = Console.WindowWidth / 2;
            int centerY = Console.WindowHeight / 2 - 5;

            // 3D layered text effect
            string[] codeAcademy3D = new string[]
            {
                @"   ██████╗ ██████╗ ██████╗ ███████╗     █████╗  ██████╗ █████╗ ██████╗ ███████╗███╗   ███╗██╗   ██╗",
                @"  ██╔════╝██╔═══██╗██╔══██╗██╔════╝    ██╔══██╗██╔════╝██╔══██╗██╔══██╗██╔════╝████╗ ████║██║   ██║",
                @"  ██║     ██║   ██║██║  ██║█████╗      ███████║██║     ███████║██║  ██║█████╗  ██╔████╔██║██║   ██║",
                @"  ██║     ██║   ██║██║  ██║██╔══╝      ██╔══██║██║     ██╔══██║██║  ██║██╔══╝  ██║╚██╔╝██║██║   ██║",
                @"  ╚██████╗╚██████╔╝██████╔╝███████╗    ██║  ██║╚██████╗██║  ██║██████╔╝███████╗██║ ╚═╝ ██║╚██████╔╝",
                @"   ╚═════╝ ╚═════╝ ╚═════╝ ╚══════╝    ╚═╝  ╚═╝ ╚═════╝╚═╝  ╚═╝╚═════╝ ╚══════╝╚═╝     ╚═╝ ╚═════╝ "
            };

            int height = codeAcademy3D.Length;
            int width = codeAcademy3D[0].Length;
            int startX = centerX - width / 2;
            int startY = centerY;

            // Shadow/depth layers
            ConsoleColor[] depthColors = new[]
            {
                ConsoleColor.DarkBlue,
                ConsoleColor.Blue,
                ConsoleColor.DarkCyan,
                ConsoleColor.Cyan,
                ConsoleColor.White
            };

            // 3D depth animation - multiple layers
            for (int layer = 0; layer < 5; layer++)
            {
                int offsetX = layer;
                int offsetY = layer;

                Console.ForegroundColor = depthColors[layer];

                for (int i = 0; i < height; i++)
                {
                    Console.SetCursorPosition(startX + offsetX, startY + i + offsetY);
                    Console.Write(codeAcademy3D[i]);
                }

                if (layer < 4)
                    Thread.Sleep(80);
            }

            // Glow pulse effect
            for (int pulse = 0; pulse < 3; pulse++)
            {
                Console.ForegroundColor = pulse % 2 == 0 ? ConsoleColor.Cyan : ConsoleColor.White;

                for (int i = 0; i < height; i++)
                {
                    Console.SetCursorPosition(startX, startY + i);
                    Console.Write(codeAcademy3D[i]);
                }

                Thread.Sleep(150);
            }

            // Tagline fade in
            string tagline = "LEARN. CODE. CREATE.";
            int tagX = centerX - tagline.Length / 2;
            int tagY = startY + height + 2;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(tagX, tagY);
            Console.Write(tagline);

            // Sparkle effect around text
            Random rand = new Random();
            for (int s = 0; s < 30; s++)
            {
                int sx = startX + rand.Next(width);
                int sy = startY + rand.Next(height);
                Console.SetCursorPosition(sx, sy);
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write('*');
                Thread.Sleep(50);
                Console.SetCursorPosition(sx, sy);
                Console.Write(codeAcademy3D[sy - startY][sx - startX]);
            }

            Thread.Sleep(500);

            // Fade out
            for (int i = 0; i < height + 4; i++)
            {
                if (startY + i < Console.WindowHeight)
                {
                    Console.SetCursorPosition(0, startY + i);
                    Console.Write(new string(' ', Console.WindowWidth));
                }
                Thread.Sleep(30);
            }
        }

        // ---- Quick Templates ----

        static void QuickTemplateMenu()
        {
            DrawPanel("  QUICK TEMPLATES  ", ConsoleColor.Magenta);

            var templates = new (string name, TransactionType type, Category cat, decimal amount, Currency cur)[]
            {
                ("Salary Income", TransactionType.Income, Category.Salary, 0, Currency.AZN),
                ("Freelance Payment", TransactionType.Income, Category.Freelance, 0, Currency.AZN),
                ("Food - Lunch", TransactionType.Expense, Category.Food, 15, Currency.AZN),
                ("Food - Grocery", TransactionType.Expense, Category.Food, 50, Currency.AZN),
                ("Transport - Taxi", TransactionType.Expense, Category.Transport, 8, Currency.AZN),
                ("Transport - Bus", TransactionType.Expense, Category.Transport, 0.6m, Currency.AZN),
                ("Housing - Rent", TransactionType.Expense, Category.Housing, 400, Currency.AZN),
                ("Utilities", TransactionType.Expense, Category.Utilities, 100, Currency.AZN),
                ("Internet", TransactionType.Expense, Category.Utilities, 40, Currency.AZN),
                ("Entertainment", TransactionType.Expense, Category.Entertainment, 30, Currency.AZN),
                ("Shopping", TransactionType.Expense, Category.Shopping, 0, Currency.AZN),
                ("Healthcare", TransactionType.Expense, Category.Healthcare, 0, Currency.AZN)
            };

            for (int i = 0; i < templates.Length; i++)
            {
                var t = templates[i];
                var color = t.type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red;
                PrintMenuItem((i + 1).ToString(), $"{t.name,-20} ({t.amount:F2} {t.cur})", color);
            }

            Console.WriteLine();
            PrintMenuItem("0", "Back", ConsoleColor.Gray);
            DrawLine(ConsoleColor.DarkGray);
            Console.Write("  Select template: ");

            if (!int.TryParse(Console.ReadLine()?.Trim(), out int sel) || sel < 1 || sel > templates.Length)
                return;

            var tpl = templates[sel - 1];

            Console.Write($"  Amount [{tpl.amount:F2}]: ");
            string? amtIn = Console.ReadLine()?.Trim();
            decimal amount = string.IsNullOrEmpty(amtIn) ? tpl.amount : (decimal.TryParse(amtIn, out decimal a) ? a : tpl.amount);

            if (amount <= 0)
            { Print("  Invalid amount.", ConsoleColor.Red); return; }

            var trans = new Transaction(tpl.type, tpl.cat, amount, tpl.cur, tpl.name);
            _service.AddTransaction(trans);

            var c = tpl.type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red;
            Print($"  ✓ {tpl.name} {amount:F2}₼ added!", c);

            if (tpl.type == TransactionType.Expense)
                CheckBudgetWarning(tpl.cat);

            Print("\n  Press any key...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        // ---- Edit/Delete Combined Menu ----

        static void EditDeleteMenu()
        {
            DrawPanel("  EDIT / DELETE  ", ConsoleColor.Yellow);

            var list = _service.GetAllTransactions();
            if (list.Count == 0)
            {
                Print("  No transactions to edit.", ConsoleColor.Yellow);
                Console.ReadKey(true);
                return;
            }

            ShowList(list);

            Console.WriteLine();
            Console.Write("  Enter number (0=back): ");
            if (!int.TryParse(Console.ReadLine()?.Trim(), out int idx) || idx < 1 || idx > list.Count)
                return;

            var t = list[idx - 1];

            DrawPanel("  OPTIONS  ", ConsoleColor.Cyan);
            PrintMenuItem("1", "Edit Transaction", ConsoleColor.Yellow);
            PrintMenuItem("2", "Delete Transaction", ConsoleColor.Red);
            PrintMenuItem("0", "Cancel", ConsoleColor.Gray);
            Console.Write("  Select: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": EditTransactionById(t); break;
                case "2": DeleteTransactionById(t.Id); break;
            }
        }

        static void EditTransactionById(Transaction t)
        {
            DrawPanel("  EDIT TRANSACTION  ", ConsoleColor.Yellow);
            Print($"  Current: {t}", ConsoleColor.DarkGray);
            Console.WriteLine();

            var cats = GetCategories(t.Type);
            for (int i = 0; i < cats.Length; i++)
                Console.WriteLine($"    {i + 1}. {cats[i]}");

            Console.Write($"\n  Category [{t.Category}]: ");
            string? catIn = Console.ReadLine()?.Trim();
            Category newCat = t.Category;
            if (!string.IsNullOrEmpty(catIn) && int.TryParse(catIn, out int ci) && ci >= 1 && ci <= cats.Length)
                newCat = cats[ci - 1];

            Console.Write($"  Amount [{t.Amount:F2}]: ");
            string? amtIn = Console.ReadLine()?.Trim();
            decimal newAmt = t.Amount;
            if (!string.IsNullOrEmpty(amtIn) && decimal.TryParse(amtIn, out decimal a) && a > 0)
                newAmt = a;

            var newCur = AskCurrency();

            Console.Write($"  Description [{t.Description}]: ");
            string? descIn = Console.ReadLine()?.Trim();
            string newDesc = string.IsNullOrEmpty(descIn) ? t.Description : descIn;

            if (_service.UpdateTransaction(t.Id, newCat, newAmt, newCur, newDesc))
                Print("  ✓ Updated successfully!", ConsoleColor.Green);
            else
                Print("  ✗ Update failed.", ConsoleColor.Red);

            Console.ReadKey(true);
        }

        static void DeleteTransactionById(Guid id)
        {
            Console.Write("  Are you sure? (y/n): ");
            if (Console.ReadLine()?.Trim().ToLower() == "y")
            {
                if (_service.RemoveTransaction(id))
                    Print("  ✓ Deleted!", ConsoleColor.Green);
                else
                    Print("  ✗ Failed.", ConsoleColor.Red);
            }
            Console.ReadKey(true);
        }

        // ---- Dashboard ----

        static void Dashboard()
        {
            DrawPanel("  DASHBOARD  ", ConsoleColor.Cyan);

            decimal income = _service.GetTotalIncome();
            decimal expenses = _service.GetTotalExpenses();
            decimal balance = income - expenses;
            int count = _service.GetTransactionCount();

            // Summary cards
            PrintColored("  [ FINANCIAL OVERVIEW ]", ConsoleColor.Yellow, true);
            Console.WriteLine();

            DrawCard("  TOTAL INCOME  ", $"+{income:F2} ₼", ConsoleColor.Green);
            DrawCard("  TOTAL EXPENSES", $"-{expenses:F2} ₼", ConsoleColor.Red);
            DrawCard("  BALANCE       ", $"{(balance >= 0 ? "+" : "")}{balance:F2} ₼", balance >= 0 ? ConsoleColor.Cyan : ConsoleColor.Red);
            DrawCard("  TRANSACTIONS  ", $"{count} items", ConsoleColor.White);

            Console.WriteLine();
            PrintColored("  [ TOP CATEGORIES ]", ConsoleColor.Yellow, true);

            var expByCat = _service.GetExpensesByCategory().OrderByDescending(x => x.Value).Take(3);
            foreach (var kvp in expByCat)
            {
                decimal pct = expenses > 0 ? kvp.Value / expenses * 100 : 0;
                string bar = new string('█', (int)(pct / 5));
                Print($"  {kvp.Key,-15} {bar,-20} {kvp.Value,8:F2} ₼ ({pct:F1}%)", ConsoleColor.Red);
            }

            Console.WriteLine();
            Print("  Press any key to continue...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        static void DrawCard(string label, string value, ConsoleColor color)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  +------------------+\n  | ");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(label);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(" |");
            Console.Write("  | ");
            Console.ForegroundColor = color;
            Console.Write(value.PadRight(16));
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(" |");
            Console.WriteLine("  +------------------+");
            Console.ResetColor();
        }

        // ---- Trend Charts ----

        static void TrendCharts()
        {
            DrawPanel("  TREND CHARTS  ", ConsoleColor.Blue);

            var transactions = _service.GetAllTransactions();
            if (transactions.Count == 0)
            {
                Print("  No data for charts.", ConsoleColor.Yellow);
                Console.ReadKey(true);
                return;
            }

            // Group by month
            var monthly = transactions
                .GroupBy(t => new { t.Date.Year, t.Date.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .TakeLast(6);

            PrintColored("  [ LAST 6 MONTHS TREND ]", ConsoleColor.Yellow, true);
            Console.WriteLine();

            foreach (var m in monthly)
            {
                string monthName = new DateTime(m.Key.Year, m.Key.Month, 1).ToString("MMM yyyy");
                decimal inc = m.Where(t => t.Type == TransactionType.Income).Sum(t => _service.ConvertToAzn(t.Amount, t.Currency));
                decimal exp = m.Where(t => t.Type == TransactionType.Expense).Sum(t => _service.ConvertToAzn(t.Amount, t.Currency));

                int incBars = Math.Min((int)(inc / 50), 20);
                int expBars = Math.Min((int)(exp / 50), 20);

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"{monthName,10} ");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(new string('▓', incBars));
                Console.Write($" +{inc,8:F0} ");

                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(new string('▓', expBars));
                Console.WriteLine($" -{exp,8:F0}");
            }

            Console.WriteLine();
            Print("  Press any key...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        // ---- Import CSV ----

        static void ImportCsv()
        {
            DrawPanel("  IMPORT CSV  ", ConsoleColor.Green);

            Print("  CSV format: Date,Type,Category,Amount,Currency,Description", ConsoleColor.DarkGray);
            Console.WriteLine();
            Console.Write("  Enter CSV filename: ");
            string? file = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(file) || !File.Exists(file))
            {
                Print("  File not found.", ConsoleColor.Red);
                Console.ReadKey(true);
                return;
            }

            int imported = 0;
            int failed = 0;

            try
            {
                var lines = File.ReadAllLines(file).Skip(1); // Skip header
                foreach (var line in lines)
                {
                    var parts = line.Split(',');
                    if (parts.Length < 6) { failed++; continue; }

                    if (DateTime.TryParse(parts[0], out DateTime date) &&
                        Enum.TryParse<TransactionType>(parts[1], out var type) &&
                        Enum.TryParse<Category>(parts[2], out var cat) &&
                        decimal.TryParse(parts[3], out decimal amount) &&
                        Enum.TryParse<Currency>(parts[4], out var cur))
                    {
                        var t = new Transaction(type, cat, amount, cur, parts[5].Trim('"'));
                        _service.AddTransaction(t);
                        imported++;
                    }
                    else { failed++; }
                }

                Print($"\n  ✓ Imported: {imported}", ConsoleColor.Green);
                if (failed > 0) Print($"  ✗ Failed: {failed}", ConsoleColor.Red);
            }
            catch (Exception ex)
            {
                Print($"  Error: {ex.Message}", ConsoleColor.Red);
            }

            Console.ReadKey(true);
        }

        // ---- Savings Goals ----

        static void SavingsGoalsMenu()
        {
            DrawPanel("  SAVINGS GOALS  ", ConsoleColor.Green);

            PrintMenuItem("1", "View Goals", ConsoleColor.Cyan);
            PrintMenuItem("2", "Add New Goal", ConsoleColor.Green);
            PrintMenuItem("3", "Update Progress", ConsoleColor.Yellow);
            PrintMenuItem("4", "Delete Goal", ConsoleColor.Red);
            PrintMenuItem("0", "Back", ConsoleColor.Gray);
            DrawLine(ConsoleColor.DarkGray);
            Console.Write("  Select: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": ViewSavingsGoals(); break;
                case "2": AddSavingsGoal(); break;
                case "3": UpdateSavingsGoal(); break;
                case "4": DeleteSavingsGoal(); break;
            }
        }

        static List<(string name, decimal target, decimal saved)> _goals = new();

        static void ViewSavingsGoals()
        {
            DrawPanel("  MY GOALS  ", ConsoleColor.Cyan);

            if (_goals.Count == 0)
            {
                Print("  No savings goals yet.", ConsoleColor.Yellow);
                Print("  Add a goal to start tracking!", ConsoleColor.DarkGray);
            }
            else
            {
                decimal balance = _service.GetBalance();

                for (int i = 0; i < _goals.Count; i++)
                {
                    var g = _goals[i];
                    decimal pct = g.Item2 > 0 ? g.Item3 / g.Item2 * 100 : 0;
                    int barLen = (int)(pct / 5);
                    barLen = Math.Clamp(barLen, 0, 20);

                    string bar = new string('█', barLen) + new string('░', 20 - barLen);
                    var color = pct >= 100 ? ConsoleColor.Green : pct >= 50 ? ConsoleColor.Yellow : ConsoleColor.Red;

                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine($"  {i + 1}. {g.Item1}");
                    Console.ForegroundColor = color;
                    Console.WriteLine($"     [{bar}] {pct:F1}%");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"     Saved: {g.Item3:F2} ₼ / Target: {g.Item2:F2} ₼");
                    Console.WriteLine();
                }

                PrintColored($"  Current Balance: {balance:F2} ₼", ConsoleColor.Cyan, false);
            }

            Console.ReadKey(true);
        }

        static void AddSavingsGoal()
        {
            Console.Write("\n  Goal name: ");
            string? name = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(name)) return;

            Console.Write("  Target amount (₼): ");
            if (!decimal.TryParse(Console.ReadLine()?.Trim(), out decimal target) || target <= 0)
            { Print("  Invalid amount.", ConsoleColor.Red); return; }

            _goals.Add((name, target, 0));
            Print($"  ✓ Goal '{name}' created!", ConsoleColor.Green);
            Console.ReadKey(true);
        }

        static void UpdateSavingsGoal()
        {
            DrawPanel("  UPDATE PROGRESS  ", ConsoleColor.Yellow);

            if (_goals.Count == 0)
            {
                Print("  No goals to update.", ConsoleColor.Yellow);
                Console.ReadKey(true);
                return;
            }

            for (int i = 0; i < _goals.Count; i++)
                Console.WriteLine($"    {i + 1}. {_goals[i].Item1} - Saved: {_goals[i].Item3:F2} / Target: {_goals[i].Item2:F2}");

            Console.Write("\n  Select goal number: ");
            if (!int.TryParse(Console.ReadLine()?.Trim(), out int idx) || idx < 1 || idx > _goals.Count)
            { Print("  Invalid selection.", ConsoleColor.Red); return; }

            var goal = _goals[idx - 1];
            Console.Write($"  Current saved: {goal.Item3:F2} ₼\n  Add amount (₼): ");
            if (!decimal.TryParse(Console.ReadLine()?.Trim(), out decimal amount) || amount <= 0)
            { Print("  Invalid amount.", ConsoleColor.Red); return; }

            var updated = (goal.Item1, goal.Item2, goal.Item3 + amount);
            _goals[idx - 1] = updated;
            Print($"  ✓ Progress updated! New total: {updated.Item3:F2} ₼", ConsoleColor.Green);
            Console.ReadKey(true);
        }

        static void DeleteSavingsGoal()
        {
            DrawPanel("  DELETE GOAL  ", ConsoleColor.Red);

            if (_goals.Count == 0)
            {
                Print("  No goals to delete.", ConsoleColor.Yellow);
                Console.ReadKey(true);
                return;
            }

            for (int i = 0; i < _goals.Count; i++)
                Console.WriteLine($"    {i + 1}. {_goals[i].Item1}");

            Console.Write("\n  Select goal number to delete: ");
            if (!int.TryParse(Console.ReadLine()?.Trim(), out int idx) || idx < 1 || idx > _goals.Count)
            { Print("  Invalid selection.", ConsoleColor.Red); return; }

            var goal = _goals[idx - 1];
            Console.Write($"  Delete '{goal.Item1}'? (y/n): ");
            if (Console.ReadLine()?.Trim().ToLower() == "y")
            {
                _goals.RemoveAt(idx - 1);
                Print($"  ✓ Goal deleted!", ConsoleColor.Green);
            }
            else
            {
                Print("  Cancelled.", ConsoleColor.Gray);
            }
            Console.ReadKey(true);
        }

        // ---- Exit Animation ----

        static void ShowExitAnimation()
        {
            Console.Clear();
            string msg = "Thank you for using AzFinancier!";
            int x = Console.WindowWidth / 2 - msg.Length / 2;
            int y = Console.WindowHeight / 2;

            Console.SetCursorPosition(x, y);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(msg);
            Thread.Sleep(800);

            Console.Clear();
            Console.ResetColor();
        }

        // ---- Data Management ----

        static void DataManagementMenu()
        {
            DrawPanel("  DATA MANAGEMENT  ", ConsoleColor.DarkRed);

            PrintMenuItem("1", "  Delete All Transactions", ConsoleColor.Red);
            PrintMenuItem("2", "  Clear Savings Goals", ConsoleColor.Yellow);
            PrintMenuItem("3", "  Clear Budget Limits", ConsoleColor.Yellow);
            PrintMenuItem("4", "  Reset Everything", ConsoleColor.DarkRed);
            PrintMenuItem("5", "  Database Info", ConsoleColor.Cyan);
            PrintMenuItem("0", "  Back", ConsoleColor.Gray);
            DrawLine(ConsoleColor.DarkGray);
            Console.Write("  Select: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": DeleteAllTransactions(); break;
                case "2": ClearSavingsGoals(); break;
                case "3": ClearBudgetLimits(); break;
                case "4": ResetEverything(); break;
                case "5": DatabaseInfo(); break;
            }
        }

        static void DeleteAllTransactions()
        {
            DrawPanel("  DELETE ALL TRANSACTIONS  ", ConsoleColor.Red);

            int count = _service.GetTransactionCount();
            if (count == 0)
            {
                Print("  No transactions to delete.", ConsoleColor.Yellow);
                Console.ReadKey(true);
                return;
            }

            Print($"  Warning: This will delete {count} transactions permanently!", ConsoleColor.DarkYellow);
            Print("  This action cannot be undone.", ConsoleColor.DarkGray);
            Console.WriteLine();
            Console.Write("  Type 'DELETE' to confirm: ");
            string? confirm = Console.ReadLine()?.Trim();

            if (confirm == "DELETE")
            {
                _service.DeleteAllTransactions();
                Print("  ✓ All transactions deleted!", ConsoleColor.Green);
            }
            else
            {
                Print("  Cancelled.", ConsoleColor.Gray);
            }
            Console.ReadKey(true);
        }

        static void ClearSavingsGoals()
        {
            DrawPanel("  CLEAR SAVINGS GOALS  ", ConsoleColor.Yellow);

            if (_goals.Count == 0)
            {
                Print("  No goals to clear.", ConsoleColor.Yellow);
                Console.ReadKey(true);
                return;
            }

            Print($"  This will delete {_goals.Count} savings goals.", ConsoleColor.DarkYellow);
            Console.Write("  Are you sure? (y/n): ");

            if (Console.ReadLine()?.Trim().ToLower() == "y")
            {
                _goals.Clear();
                Print("  ✓ Savings goals cleared!", ConsoleColor.Green);
            }
            else
            {
                Print("  Cancelled.", ConsoleColor.Gray);
            }
            Console.ReadKey(true);
        }

        static void ClearBudgetLimits()
        {
            DrawPanel("  CLEAR BUDGET LIMITS  ", ConsoleColor.Yellow);

            var limits = _service.GetAllBudgetLimits();
            if (limits.Count == 0)
            {
                Print("  No budget limits to clear.", ConsoleColor.Yellow);
                Console.ReadKey(true);
                return;
            }

            Print($"  This will remove {limits.Count} budget limits.", ConsoleColor.DarkYellow);
            Console.Write("  Are you sure? (y/n): ");

            if (Console.ReadLine()?.Trim().ToLower() == "y")
            {
                _service.ClearAllBudgetLimits();
                Print("  ✓ Budget limits cleared!", ConsoleColor.Green);
            }
            else
            {
                Print("  Cancelled.", ConsoleColor.Gray);
            }
            Console.ReadKey(true);
        }

        static void ResetEverything()
        {
            DrawPanel("  RESET EVERYTHING  ", ConsoleColor.DarkRed);

            Print("  ⚠ DANGER ZONE ⚠", ConsoleColor.Red);
            Print("  This will DELETE:", ConsoleColor.White);
            Print("    • All transactions", ConsoleColor.DarkGray);
            Print("    • All savings goals", ConsoleColor.DarkGray);
            Print("    • All budget limits", ConsoleColor.DarkGray);
            Print("    • Database will be reset", ConsoleColor.DarkGray);
            Console.WriteLine();
            Console.Write("  Type 'RESET ALL' to completely reset: ");
            string? confirm = Console.ReadLine()?.Trim();

            if (confirm == "RESET ALL")
            {
                _service.ResetDatabase();
                _goals.Clear();
                Print("  ✓ Everything has been reset!", ConsoleColor.Green);
                Print("  Starting fresh...", ConsoleColor.Cyan);
            }
            else
            {
                Print("  Cancelled.", ConsoleColor.Gray);
            }
            Console.ReadKey(true);
        }

        static void DatabaseInfo()
        {
            DrawPanel("  DATABASE INFO  ", ConsoleColor.Cyan);

            var info = _service.GetDatabaseInfo();
            Console.WriteLine();
            PrintColored("  [ STATISTICS ]", ConsoleColor.Yellow, true);
            Print($"  Total Transactions: {info.TransactionCount}", ConsoleColor.White);
            Print($"  Total Income: +{info.TotalIncome:F2} ₼", ConsoleColor.Green);
            Print($"  Total Expenses: -{info.TotalExpenses:F2} ₼", ConsoleColor.Red);
            Print($"  Current Balance: {info.Balance:F2} ₼", info.Balance >= 0 ? ConsoleColor.Cyan : ConsoleColor.Red);
            Console.WriteLine();
            PrintColored("  [ STORAGE ]", ConsoleColor.Yellow, true);
            Print($"  Database Size: {info.DatabaseSizeKB:F2} KB", ConsoleColor.White);
            Print($"  First Transaction: {info.FirstTransactionDate?.ToString("yyyy-MM-dd") ?? "N/A"}", ConsoleColor.White);
            Print($"  Last Transaction: {info.LastTransactionDate?.ToString("yyyy-MM-dd") ?? "N/A"}", ConsoleColor.White);
            Console.WriteLine();
            Print("  Press any key...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        // ---- Currency Tracker ----

        static async Task CurrencyTrackerMenu()
        {
            DrawPanel("  CURRENCY TRACKER  ", ConsoleColor.DarkCyan);

            PrintMenuItem("1", "  Update Rates (Live)", ConsoleColor.Green);
            PrintMenuItem("2", "  View Current Rates", ConsoleColor.Cyan);
            PrintMenuItem("3", "  Rate History", ConsoleColor.Yellow);
            PrintMenuItem("4", "  Set Rate Alert", ConsoleColor.Magenta);
            PrintMenuItem("0", "  Back", ConsoleColor.Gray);
            DrawLine(ConsoleColor.DarkGray);
            Console.Write("  Select: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": await UpdateCurrencyRates(); break;
                case "2": ViewCurrentRates(); break;
                case "3": ShowRateHistory(); break;
                case "4": SetRateAlert(); break;
            }
        }

        static async Task UpdateCurrencyRates()
        {
            DrawPanel("  UPDATING RATES  ", ConsoleColor.Green);
            Print("  Fetching live rates from API...", ConsoleColor.DarkGray);

            bool success = await _currencyTracker.UpdateRatesAsync();

            if (success)
            {
                Print($"\n  ✓ Rates updated!", ConsoleColor.Green);
                Print($"  Last update: {_currencyTracker.LastUpdate:HH:mm:ss}", ConsoleColor.DarkGray);
                ViewCurrentRates(false);
            }
            else
            {
                Print("\n  ✗ Failed to fetch rates. Using defaults.", ConsoleColor.Red);
                Print("  Check your internet connection.", ConsoleColor.DarkGray);
                Console.ReadKey(true);
            }
        }

        static void ViewCurrentRates(bool waitForKey = true)
        {
            DrawPanel("  CURRENT EXCHANGE RATES  ", ConsoleColor.Cyan);

            // Store previous rates for comparison
            decimal prevUsd = _currencyTracker.LastUsdRate;
            decimal prevEur = _currencyTracker.LastEurRate;

            var usdChange = _currencyTracker.GetRateChangeIndicator(_currencyTracker.LastUsdRate, 1.70m);
            var eurChange = _currencyTracker.GetRateChangeIndicator(_currencyTracker.LastEurRate, 2.00m);

            var usdColor = _currencyTracker.GetRateChangeColor(_currencyTracker.LastUsdRate, 1.70m);
            var eurColor = _currencyTracker.GetRateChangeColor(_currencyTracker.LastEurRate, 2.00m);

            Console.WriteLine();
            DrawCard("  USD/AZN  ", $"{_currencyTracker.LastUsdRate:F4} {usdChange}", usdColor);
            DrawCard("  EUR/AZN  ", $"{_currencyTracker.LastEurRate:F4} {eurChange}", eurColor);

            Console.WriteLine();
            PrintColored("  [ RECOMMENDATION ]", ConsoleColor.Yellow, true);
            string rec = _currencyTracker.GetRecommendation();
            Print($"  {rec}", ConsoleColor.White);

            Console.WriteLine();
            Print($"  Updated: {_currencyTracker.LastUpdate:yyyy-MM-dd HH:mm}", ConsoleColor.DarkGray);

            if (waitForKey)
            {
                Console.WriteLine();
                Print("  Press any key...", ConsoleColor.DarkGray);
                Console.ReadKey(true);
            }
        }

        static List<(DateTime date, decimal usd, decimal eur)> _rateHistory = new();

        static void ShowRateHistory()
        {
            DrawPanel("  RATE HISTORY  ", ConsoleColor.Yellow);

            // Add current rates to history
            if (_rateHistory.Count == 0 || 
                _rateHistory.Last().date.Date != DateTime.Now.Date)
            {
                _rateHistory.Add((DateTime.Now, _currencyTracker.LastUsdRate, _currencyTracker.LastEurRate));
            }

            if (_rateHistory.Count == 0)
            {
                Print("  No history yet. Update rates first!", ConsoleColor.Yellow);
            }
            else
            {
                PrintColored("  [ LAST 10 UPDATES ]", ConsoleColor.Yellow, true);
                Console.WriteLine();
                Console.WriteLine($"  {"Date",-12} {"USD",-12} {"EUR",-12} {"Change",-10}");
                DrawLine(ConsoleColor.DarkGray);

                for (int i = Math.Max(0, _rateHistory.Count - 10); i < _rateHistory.Count; i++)
                {
                    var h = _rateHistory[i];
                    decimal usdChange = i > 0 ? h.usd - _rateHistory[i-1].usd : 0;
                    string changeStr = usdChange > 0.001m ? "▲" : usdChange < -0.001m ? "▼" : "-";
                    
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write($"  {h.date:MM-dd HH:mm}  ");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write($"{h.usd,-12:F3}");
                    Console.Write($"{h.eur,-12:F3}");
                    Console.ForegroundColor = usdChange > 0 ? ConsoleColor.Green : usdChange < 0 ? ConsoleColor.Red : ConsoleColor.Gray;
                    Console.WriteLine($"{changeStr,-10}");
                }
            }

            Console.WriteLine();
            Print("  Press any key...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        static (decimal usdTarget, decimal eurTarget, bool enabled) _rateAlert = (0, 0, false);

        static void SetRateAlert()
        {
            DrawPanel("  SET RATE ALERT  ", ConsoleColor.Magenta);

            Print("  Get notified when rates reach your target!", ConsoleColor.DarkGray);
            Console.WriteLine();

            Console.Write("  Enable alerts? (y/n): ");
            _rateAlert.enabled = Console.ReadLine()?.Trim().ToLower() == "y";

            if (!_rateAlert.enabled)
            {
                Print("  Alerts disabled.", ConsoleColor.Gray);
                Console.ReadKey(true);
                return;
            }

            Console.Write($"  Target USD rate (current: {_currencyTracker.LastUsdRate:F3}): ");
            if (decimal.TryParse(Console.ReadLine()?.Trim(), out decimal usdTarget))
                _rateAlert.usdTarget = usdTarget;

            Console.Write($"  Target EUR rate (current: {_currencyTracker.LastEurRate:F3}): ");
            if (decimal.TryParse(Console.ReadLine()?.Trim(), out decimal eurTarget))
                _rateAlert.eurTarget = eurTarget;

            Print($"\n  ✓ Alert set!", ConsoleColor.Green);
            Print($"  Will notify when USD reaches {_rateAlert.usdTarget:F3} or EUR reaches {_rateAlert.eurTarget:F3}", ConsoleColor.DarkGray);

            // Check immediately
            CheckRateAlert();

            Console.ReadKey(true);
        }

        static void CheckRateAlert()
        {
            if (!_rateAlert.enabled) return;

            bool usdHit = _rateAlert.usdTarget > 0 && 
                Math.Abs(_currencyTracker.LastUsdRate - _rateAlert.usdTarget) < 0.05m;
            bool eurHit = _rateAlert.eurTarget > 0 && 
                Math.Abs(_currencyTracker.LastEurRate - _rateAlert.eurTarget) < 0.05m;

            if (usdHit || eurHit)
            {
                Console.WriteLine();
                DrawPanel("  ALERT TRIGGERED!  ", ConsoleColor.Red);
                if (usdHit) Print($"  🔔 USD rate reached {_rateAlert.usdTarget:F3}!", ConsoleColor.Yellow);
                if (eurHit) Print($"  🔔 EUR rate reached {_rateAlert.eurTarget:F3}!", ConsoleColor.Yellow);
                Print("  Time to exchange!", ConsoleColor.Green);
            }
        }

        // ---- Authentication Menu ----

        static async Task<bool> ShowAuthMenu()
        {
            while (true)
            {
                DrawPanel("  AZFINANCIER - LOGIN  ", ConsoleColor.Cyan);

                PrintMenuItem("1", "  Login", ConsoleColor.Green);
                PrintMenuItem("2", "  Register", ConsoleColor.Yellow);
                PrintMenuItem("3", "  View Users", ConsoleColor.Blue);
                PrintMenuItem("0", "  Exit", ConsoleColor.Red);
                DrawLine(ConsoleColor.DarkGray);
                Console.Write("  Select: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        if (LoginUser())
                            return true;
                        break;
                    case "2":
                        if (RegisterUser())
                            continue; // Go back to login screen
                        break;
                    case "3":
                        ViewUsers();
                        break;
                    case "0":
                        return false; // Exit application
                    default:
                        Print("  Invalid option!", ConsoleColor.Red);
                        Thread.Sleep(500);
                        break;
                }
            }
        }

        static bool LoginUser()
        {
            DrawPanel("  LOGIN  ", ConsoleColor.Green);

            Console.Write("  Username: ");
            string? username = Console.ReadLine()?.Trim();

            Console.Write("  Password: ");
            string? password = ReadPassword();

            if (_authService.Login(username ?? "", password ?? ""))
            {
                Print($"\n  ✓ Welcome, {username}!", ConsoleColor.Green);
                Thread.Sleep(800);
                return true;
            }
            else
            {
                Print("\n  ✗ Invalid username or password!", ConsoleColor.Red);
                Console.ReadKey(true);
                return false;
            }
        }

        static bool RegisterUser()
        {
            DrawPanel("  REGISTER  ", ConsoleColor.Yellow);

            Console.Write("  Username (min 3 chars): ");
            string? username = Console.ReadLine()?.Trim();

            Console.Write("  Password (min 4 chars): ");
            string? password = ReadPassword();

            Console.Write("  Confirm password: ");
            string? confirmPassword = ReadPassword();

            if (password != confirmPassword)
            {
                Print("\n  ✗ Passwords do not match!", ConsoleColor.Red);
                Console.ReadKey(true);
                return false;
            }

            if (_authService.Register(username ?? "", password ?? ""))
            {
                Print($"\n  ✓ User '{username}' created! Please login.", ConsoleColor.Green);
                Console.ReadKey(true);
                return true;
            }
            else
            {
                Print("\n  ✗ Registration failed! Username may already exist.", ConsoleColor.Red);
                Console.ReadKey(true);
                return false;
            }
        }

        static void ViewUsers()
        {
            DrawPanel("  REGISTERED USERS  ", ConsoleColor.Blue);

            var users = _authService.GetAllUsers();
            if (users.Count == 0)
            {
                Print("  No users registered yet.", ConsoleColor.Yellow);
            }
            else
            {
                PrintColored("  [ USER LIST ]", ConsoleColor.Yellow, true);
                Console.WriteLine();
                Console.WriteLine($"  {"#",-4} {"Username",-20} {"Created",-20}");
                DrawLine(ConsoleColor.DarkGray);

                for (int i = 0; i < users.Count; i++)
                {
                    var u = users[i];
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write($"  {i + 1,-4}");
                    Console.Write($"{u.Username,-20}");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"{u.CreatedAt:yyyy-MM-dd HH:mm}");
                }
            }

            Console.WriteLine();
            Print("  Press any key...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        static string ReadPassword()
        {
            var password = new System.Text.StringBuilder();
            while (true)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                else if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password.Remove(password.Length - 1, 1);
                        Console.Write("\b \b");
                    }
                }
                else
                {
                    password.Append(key.KeyChar);
                    Console.Write("*");
                }
            }
            return password.ToString();
        }

        static void Print(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}
