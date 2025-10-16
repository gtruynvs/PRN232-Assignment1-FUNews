using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;
using System.Text.Json;

namespace FUNews.RpWeb.Pages
{
    public class LoginTestModel : PageModel
    {
        private readonly ApiClient _apiClient;

        public LoginTestModel(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public string ResultMessage { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }
        public string? ResponseDetails { get; set; }

        public async Task OnPostAsync(string email, string password)
        {
            try
            {
                Console.WriteLine($"Testing login with email: {email}");
                
                var loginDTO = new LoginDTO
                {
                    UsernameOrEmail = email,
                    Password = password
                };

                Console.WriteLine($"Sending login request to API...");
                var response = await _apiClient.LoginAsync(loginDTO);
                
                Console.WriteLine($"Login response received: {response?.Success}");

                if (response?.Success == true)
                {
                    ResultMessage = "✅ Login successful!";
                    IsSuccess = true;
                    ResponseDetails = JsonSerializer.Serialize(response, new JsonSerializerOptions { WriteIndented = true });
                }
                else
                {
                    ResultMessage = $"❌ Login failed: {response?.Message ?? "Unknown error"}";
                    IsSuccess = false;
                    ResponseDetails = JsonSerializer.Serialize(response, new JsonSerializerOptions { WriteIndented = true });
                }
            }
            catch (Exception ex)
            {
                ResultMessage = $"❌ Exception occurred: {ex.Message}";
                IsSuccess = false;
                ResponseDetails = ex.ToString();
                Console.WriteLine($"Login test exception: {ex}");
            }
        }
    }
}
