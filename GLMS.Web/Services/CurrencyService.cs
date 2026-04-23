using System.Text.Json;

namespace GLMS.Web.Services
{
    public class CurrencyService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CurrencyService> _logger;

        private const string ApiUrl = "https://open.er-api.com/v6/latest/USD";

        public CurrencyService(HttpClient httpClient, ILogger<CurrencyService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<decimal> GetUsedToZarRateAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(ApiUrl);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                var zarRate = doc.RootElement
                    .GetProperty("rates")
                    .GetProperty("ZAR")
                    .GetDecimal();

                _logger.LogInformation("Fetched USD to ZAR exchange rate: {Rate}", zarRate);
                return zarRate;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error fetching USD to ZAR exchange rate. Using rate of 16.50");
                return 16.50m; // Default rate in case of failure
            }
        }

        public static decimal ConvertUsdToZar(decimal usdAmount, decimal rate)
        {
            if (usdAmount < 0)
                throw new ArgumentException("The cost cannot be negative. There's a mistake within the invoice");

            if (rate <= 0)
                throw new ArgumentException("The exchange rate must be greater than zero.");

            return Math.Round(usdAmount * rate, 2);
        }
    }
}
