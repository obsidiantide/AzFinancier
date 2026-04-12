using System.Text.Json;
using Azfinancer.Models;

namespace Azfinancer.Services
{
    public class AiAdvisorService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        public AiAdvisorService(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
        }

        public async Task<string> AskAI(string question, TransactionService service)
        {
            string context = GetMoneyInfo(service);
            string prompt = "You are a finance advisor. User data:\n" + context + "\n\nUser question: " + question;

            string jsonRequest = "{"
                + '"' + "model" + '"' + ":" + '"' + "llama-3.1-8b-instant" + '"' + ","
                + '"' + "messages" + '"' + ":[{"
                + '"' + "role" + '"' + ":" + '"' + "system" + '"' + ","
                + '"' + "content" + '"' + ":" + '"' + "You are a helpful finance advisor. Keep answers short and simple." + '"'
                + "},{"
                + '"' + "role" + '"' + ":" + '"' + "user" + '"' + ","
                + '"' + "content" + '"' + ":" + '"' + EscapeJson(prompt) + '"'
                + "}],"
                + '"' + "max_tokens" + '"' + ":500"
                + "}";

            try
            {
                var content = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("https://api.groq.com/openai/v1/chat/completions", content);
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return "API Error: " + (int)response.StatusCode;

                using var doc = JsonDocument.Parse(responseText);
                string answer = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString() ?? "No answer";

                return answer;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<string> GetBudgetPlan(TransactionService service)
        {
            return await AskAI("Create a simple monthly budget plan based on my data.", service);
        }

        public async Task<string> GetSavingsTips(TransactionService service)
        {
            return await AskAI("Give me 3 tips to save money based on my spending.", service);
        }

        public async Task<string> GetAnalysis(TransactionService service)
        {
            return await AskAI("Briefly analyze my spending. What should I change?", service);
        }

        private string GetMoneyInfo(TransactionService service)
        {
            decimal income = service.GetTotalIncome();
            decimal expenses = service.GetTotalExpenses();
            decimal balance = service.GetBalance();

            string info = "Income: $" + income + ", Expenses: $" + expenses + ", Balance: $" + balance + "\n";

            var expByCat = service.GetExpensesByCategory();
            if (expByCat.Count > 0)
            {
                info += "Expenses by category:\n";
                foreach (var item in expByCat)
                {
                    info += "- " + item.Key + ": $" + item.Value + "\n";
                }
            }

            return info;
        }

        private string EscapeJson(string text)
        {
            return text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "");
        }

        public static string LoadApiKey()
        {
            string path = "apikey.txt";
            if (File.Exists(path))
                return File.ReadAllText(path).Trim();
            return "";
        }

        public static void SaveApiKey(string key)
        {
            File.WriteAllText("apikey.txt", key);
        }
    }
}
