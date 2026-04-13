using System.Text.Json;
using Azfinancer.Models;

namespace Azfinancer.Services
{
    public class AiAdvisorService
    {
        private readonly HttpClient _http;

        public AiAdvisorService(string apiKey)
        {
            _http = new HttpClient();
            _http.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
        }

        public async Task<string> AskAI(string question, TransactionService service)
        {
            string userPrompt = "User data:\n" + GetMoneyInfo(service) + "\nQuestion: " + question;

            var request = new
            {
                model = "llama-3.1-8b-instant",
                messages = new[]
                {
                    new { role = "system", content = "You are a helpful finance advisor. Keep answers short and simple." },
                    new { role = "user", content = userPrompt }
                },
                max_tokens = 500
            };

            string json = JsonSerializer.Serialize(request);

            try
            {
                var response = await _http.PostAsync(
                    "https://api.groq.com/openai/v1/chat/completions",
                    new StringContent(json, System.Text.Encoding.UTF8, "application/json"));

                string body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return "API Error: " + (int)response.StatusCode;

                using var doc = JsonDocument.Parse(body);
                return doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString() ?? "No answer";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public Task<string> GetBudgetPlan(TransactionService s)
            => AskAI("Create a simple monthly budget plan based on my data.", s);

        public Task<string> GetSavingsTips(TransactionService s)
            => AskAI("Give me 3 tips to save money based on my spending.", s);

        public Task<string> GetAnalysis(TransactionService s)
            => AskAI("Briefly analyze my spending. What should I change?", s);

        private string GetMoneyInfo(TransactionService service)
        {
            string info = $"Income: {service.GetTotalIncome()}, Expenses: {service.GetTotalExpenses()}, Balance: {service.GetBalance()}\n";

            foreach (var item in service.GetExpensesByCategory())
                info += $"- {item.Key}: {item.Value}\n";

            return info;
        }

        public static string LoadApiKey()
        {
            if (File.Exists("apikey.txt"))
                return File.ReadAllText("apikey.txt").Trim();
            return "";
        }

        public static void SaveApiKey(string key)
            => File.WriteAllText("apikey.txt", key);
    }
}
