using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Azfinancer.Models;

namespace Azfinancer.Services
{
    public class AiAdvisorService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;
        private const string GroqApiUrl = "https://api.groq.com/openai/v1/chat/completions";
        private const string Model = "llama-3.1-8b-instant";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public AiAdvisorService(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }

        public async Task<string> GetFinancialAdviceAsync(string userQuestion, TransactionService transactionService)
        {
            string context = BuildFinancialContext(transactionService);
            string systemPrompt = BuildSystemPrompt(context);

            var requestBody = new
            {
                model = Model,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userQuestion }
                },
                temperature = 0.7,
                max_tokens = 1024
            };

            try
            {
                string jsonBody = JsonSerializer.Serialize(requestBody, JsonOptions);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(GroqApiUrl, content);
                string responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return $"[API Error {(int)response.StatusCode}]: Unable to get AI advice. Please check your API key.";
                }

                using var doc = JsonDocument.Parse(responseBody);
                var messageContent = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                return messageContent ?? "No response received from AI.";
            }
            catch (HttpRequestException ex)
            {
                return $"[Network Error]: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"[Error]: {ex.Message}";
            }
        }

        public async Task<string> GetBudgetPlanAsync(TransactionService transactionService)
        {
            string question = "Based on my financial data, create a simple monthly budget plan. " +
                              "Suggest how I should allocate my income across different categories. " +
                              "Include specific dollar amounts and percentages.";
            return await GetFinancialAdviceAsync(question, transactionService);
        }

        public async Task<string> GetSavingsTipsAsync(TransactionService transactionService)
        {
            string question = "Analyze my spending patterns and give me 5 practical tips to save more money. " +
                              "Be specific based on my actual spending categories.";
            return await GetFinancialAdviceAsync(question, transactionService);
        }

        public async Task<string> GetSpendingAnalysisAsync(TransactionService transactionService)
        {
            string question = "Give me a detailed analysis of my spending habits. " +
                              "What am I spending too much on? Where am I doing well? " +
                              "What changes would have the biggest impact?";
            return await GetFinancialAdviceAsync(question, transactionService);
        }

        private string BuildFinancialContext(TransactionService transactionService)
        {
            var sb = new StringBuilder();
            decimal balance = transactionService.GetBalance();
            decimal totalIncome = transactionService.GetTotalIncome();
            decimal totalExpenses = transactionService.GetTotalExpenses();
            int count = transactionService.GetTransactionCount();

            sb.AppendLine($"Total transactions: {count}");
            sb.AppendLine($"Total income: ${totalIncome:F2}");
            sb.AppendLine($"Total expenses: ${totalExpenses:F2}");
            sb.AppendLine($"Net balance: ${balance:F2}");

            var expensesByCategory = transactionService.GetExpensesByCategory();
            if (expensesByCategory.Count > 0)
            {
                sb.AppendLine("\nExpenses by category:");
                foreach (var kvp in expensesByCategory.OrderByDescending(x => x.Value))
                {
                    double pct = totalExpenses > 0 ? (double)(kvp.Value / totalExpenses * 100) : 0;
                    sb.AppendLine($"  - {kvp.Key}: ${kvp.Value:F2} ({pct:F1}%)");
                }
            }

            var incomeByCategory = transactionService.GetIncomeByCategory();
            if (incomeByCategory.Count > 0)
            {
                sb.AppendLine("\nIncome by category:");
                foreach (var kvp in incomeByCategory.OrderByDescending(x => x.Value))
                {
                    sb.AppendLine($"  - {kvp.Key}: ${kvp.Value:F2}");
                }
            }

            var recent = transactionService.GetAllTransactions().Take(10).ToList();
            if (recent.Count > 0)
            {
                sb.AppendLine("\nRecent transactions (last 10):");
                foreach (var t in recent)
                {
                    string sign = t.Type == TransactionType.Income ? "+" : "-";
                    sb.AppendLine($"  [{t.Date:yyyy-MM-dd}] {sign}${t.Amount:F2} | {t.Category} | {t.Description}");
                }
            }

            return sb.ToString();
        }

        private string BuildSystemPrompt(string financialContext)
        {
            return $@"You are AzFinancier AI Advisor — a friendly, professional personal finance assistant.
You help users improve their financial literacy and make better money decisions.

The user's current financial data:
{financialContext}

Guidelines:
- Give practical, actionable advice
- Use the user's actual financial data when available
- Be encouraging but honest
- Keep responses concise (under 300 words)
- Use simple language, avoid jargon
- If the user has no data yet, give general financial literacy tips
- Format your response with clear structure (numbered lists, bullet points)";
        }

        private const string DefaultApiKey = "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";

        public static string LoadApiKey()
        {
            string configPath = "groq_config.json";
            if (File.Exists(configPath))
            {
                try
                {
                    string json = File.ReadAllText(configPath);
                    using var doc = JsonDocument.Parse(json);
                    var key = doc.RootElement.GetProperty("api_key").GetString();
                    if (!string.IsNullOrWhiteSpace(key)) return key;
                }
                catch { }
            }

            string? envKey = Environment.GetEnvironmentVariable("GROQ_API_KEY");
            if (!string.IsNullOrWhiteSpace(envKey))
                return envKey;

            return DefaultApiKey;
        }

        public static void SaveApiKey(string apiKey)
        {
            string json = JsonSerializer.Serialize(new { api_key = apiKey }, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("groq_config.json", json);
        }
    }
}
