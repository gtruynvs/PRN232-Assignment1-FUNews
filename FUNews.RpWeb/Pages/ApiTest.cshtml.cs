using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages
{
    public class ApiTestModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly IConfiguration _configuration;

        public ApiTestModel(ApiClient apiClient, IConfiguration configuration)
        {
            _apiClient = apiClient;
            _configuration = configuration;
        }

        public string ApiBaseUrl { get; set; } = string.Empty;
        public bool IsApiConnected { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public List<NewsArticleVM> NewsArticles { get; set; } = new();

        public async Task OnGetAsync()
        {
            ApiBaseUrl = _configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7000/api";
            
            try
            {
                Console.WriteLine("Testing API connection...");
                NewsArticles = await _apiClient.GetNewsArticlesAsync();
                IsApiConnected = true;
                Console.WriteLine($"API test successful. Loaded {NewsArticles.Count} articles.");
            }
            catch (Exception ex)
            {
                IsApiConnected = false;
                ErrorMessage = ex.Message;
                Console.WriteLine($"API test failed: {ex.Message}");
            }
        }
    }
}
