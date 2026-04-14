using System.Net.Http;
using System.Text.Json;

namespace Azfinancer.Services
{
    public class CurrencyTrackerService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl = "https://api.exchangerate-api.com/v4/latest/USD";
        
        public decimal LastUsdRate { get; private set; } = 1.70m;
        public decimal LastEurRate { get; private set; } = 2.00m;
        public DateTime LastUpdate { get; private set; }

        public CurrencyTrackerService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<bool> UpdateRatesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_apiUrl);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var data = JsonSerializer.Deserialize<ExchangeRateResponse>(json);
                    
                    if (data?.rates != null)
                    {
                        // Convert from USD to AZN
                        if (data.rates.TryGetValue("AZN", out double aznRate))
                        {
                            LastUsdRate = (decimal)aznRate;
                        }
                        
                        // EUR to AZN (EUR/USD * USD/AZN)
                        if (data.rates.TryGetValue("EUR", out double eurToUsd) && 
                            data.rates.TryGetValue("AZN", out double usdToAzn))
                        {
                            LastEurRate = (decimal)(usdToAzn / eurToUsd);
                        }
                        
                        LastUpdate = DateTime.Now;
                        return true;
                    }
                }
            }
            catch
            {
                // Fallback to default rates
            }
            return false;
        }

        public string GetRateChangeIndicator(decimal currentRate, decimal previousRate)
        {
            decimal change = currentRate - previousRate;
            if (change > 0.01m) return "▲ UP";
            if (change < -0.01m) return "▼ DOWN";
            return "= STABLE";
        }

        public ConsoleColor GetRateChangeColor(decimal currentRate, decimal previousRate)
        {
            decimal change = currentRate - previousRate;
            if (change > 0.01m) return ConsoleColor.Green;  // Good for selling USD
            if (change < -0.01m) return ConsoleColor.Red;    // Good for buying USD
            return ConsoleColor.Gray;
        }

        public string GetRecommendation()
        {
            decimal usdDiff = LastUsdRate - 1.70m;
            decimal eurDiff = LastEurRate - 2.00m;

            if (usdDiff < -0.05m)
                return "💡 Good time to BUY USD!";
            if (usdDiff > 0.05m)
                return "💡 Good time to SELL USD!";
            if (eurDiff < -0.10m)
                return "💡 Good time to BUY EUR!";
            if (eurDiff > 0.10m)
                return "💡 Good time to SELL EUR!";
            
            return "📊 Rates are stable";
        }

        public string FormatRateInfo()
        {
            return $"1 USD = {LastUsdRate:F3} AZN | 1 EUR = {LastEurRate:F3} AZN";
        }

        private class ExchangeRateResponse
        {
            public string? base_code { get; set; }
            public Dictionary<string, double>? rates { get; set; }
        }
    }
}
