using System.Text;
using System.Text.Json;
using FUNews.RpWeb.Models;

namespace FUNews.RpWeb.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _baseUrl;

        public ApiClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _baseUrl = _configuration["ApiSettings:BaseUrl"] ?? "http://localhost:7000/api";
        }

        // News Articles
        public async Task<List<NewsArticleVM>> GetNewsArticlesAsync(bool includeInactive = false)
        {
            try
            {
                var url = $"{_baseUrl}/NewsArticles?includeInactive={includeInactive}";
                Console.WriteLine($"API Request: {url}");
                
                var response = await _httpClient.GetAsync(url);
                Console.WriteLine($"API Response Status: {response.StatusCode}");
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"API Error: {errorContent}");
                    return new List<NewsArticleVM>();
                }
                
                return await response.ReadAsAsync<List<NewsArticleVM>>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Exception: {ex.Message}");
                return new List<NewsArticleVM>();
            }
        }

        public async Task<NewsArticleVM?> GetNewsArticleAsync(string id)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/NewsArticles/{id}");
            return await response.ReadAsAsync<NewsArticleVM>();
        }

        public async Task<NewsArticleVM?> CreateNewsArticleAsync(CreateNewsDTO createNewsDTO)
        {
            try
            {
                var json = JsonSerializer.Serialize(createNewsDTO);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                Console.WriteLine($"Creating news article: {json}");
                var response = await _httpClient.PostAsync($"{_baseUrl}/NewsArticles", content);
                Console.WriteLine($"Create response status: {response.StatusCode}");
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Create error: {errorContent}");
                    Console.WriteLine($"Create error status: {response.StatusCode}");
                    Console.WriteLine($"Create error headers: {string.Join(", ", response.Headers.Select(h => $"{h.Key}={string.Join(",", h.Value)}"))}");
                    return null;
                }
                
                return await response.ReadAsAsync<NewsArticleVM>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Create exception: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> UpdateNewsArticleAsync(string id, UpdateNewsDTO updateNewsDTO)
        {
            try
            {
                var json = JsonSerializer.Serialize(updateNewsDTO);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                Console.WriteLine($"Updating news article {id}: {json}");
                var response = await _httpClient.PutAsync($"{_baseUrl}/NewsArticles/{id}", content);
                Console.WriteLine($"Update response status: {response.StatusCode}");
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Update error: {errorContent}");
                }
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Update exception: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteNewsArticleAsync(string id)
        {
            try
            {
                Console.WriteLine($"Deleting news article {id}");
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/NewsArticles/{id}");
                Console.WriteLine($"Delete response status: {response.StatusCode}");
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Delete error: {errorContent}");
                }
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Delete exception: {ex.Message}");
                return false;
            }
        }

        public async Task<List<NewsArticleVM>> SearchNewsArticlesAsync(string keyword)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/NewsArticles/search?keyword={Uri.EscapeDataString(keyword)}");
            return await response.ReadAsAsync<List<NewsArticleVM>>();
        }

        public async Task<List<NewsArticleVM>> GetActiveNewsArticlesAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/NewsArticles/active");
            return await response.ReadAsAsync<List<NewsArticleVM>>();
        }

        public async Task<List<NewsArticleVM>> GetNewsArticlesByAuthorAsync(short authorId)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/NewsArticles/author/{authorId}");
            return await response.ReadAsAsync<List<NewsArticleVM>>();
        }

        public async Task<List<NewsArticleVM>> GetNewsArticlesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/NewsArticles/date-range?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");
            return await response.ReadAsAsync<List<NewsArticleVM>>();
        }

        // Categories
        public async Task<List<CategoryVM>> GetCategoriesAsync()
        {
            // Prefer including inactive so users can reactivate
            try
            {
                var respAll = await _httpClient.GetAsync($"{_baseUrl}/Categories?includeInactive=true");
                if (respAll.IsSuccessStatusCode)
                {
                    return await respAll.ReadAsAsync<List<CategoryVM>>();
                }
            }
            catch { /* fallback below */ }

            var response = await _httpClient.GetAsync($"{_baseUrl}/Categories");
            return await response.ReadAsAsync<List<CategoryVM>>();
        }

        public async Task<CategoryVM?> GetCategoryAsync(short id)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/Categories/{id}");
            return await response.ReadAsAsync<CategoryVM>();
        }

        public async Task<CategoryVM?> CreateCategoryAsync(CreateCategoryDTO createCategoryDTO)
        {
            var json = JsonSerializer.Serialize(createCategoryDTO);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/Categories", content);
            return await response.ReadAsAsync<CategoryVM>();
        }

        public async Task<bool> UpdateCategoryAsync(short id, UpdateCategoryDTO updateCategoryDTO)
        {
            var json = JsonSerializer.Serialize(updateCategoryDTO);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/Categories/{id}", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteCategoryAsync(short id)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/Categories/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<CategoryVM>> SearchCategoriesAsync(string keyword)
        {
            try
            {
                var respAll = await _httpClient.GetAsync($"{_baseUrl}/Categories/search?keyword={Uri.EscapeDataString(keyword)}&includeInactive=true");
                if (respAll.IsSuccessStatusCode)
                {
                    return await respAll.ReadAsAsync<List<CategoryVM>>();
                }
            }
            catch { /* fallback below */ }

            var response = await _httpClient.GetAsync($"{_baseUrl}/Categories/search?keyword={Uri.EscapeDataString(keyword)}");
            return await response.ReadAsAsync<List<CategoryVM>>();
        }

        // Tags
        public async Task<List<TagVM>> GetTagsAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/Tags");
            return await response.ReadAsAsync<List<TagVM>>();
        }

        public async Task<TagVM?> GetTagAsync(int id)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/Tags/{id}");
            return await response.ReadAsAsync<TagVM>();
        }

        public async Task<TagVM?> CreateTagAsync(CreateTagDTO createTagDTO)
        {
            var json = JsonSerializer.Serialize(createTagDTO);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/Tags", content);
            return await response.ReadAsAsync<TagVM>();
        }

        public async Task<bool> UpdateTagAsync(int id, UpdateTagDTO updateTagDTO)
        {
            var json = JsonSerializer.Serialize(updateTagDTO);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/Tags/{id}", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteTagAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/Tags/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<TagVM>> SearchTagsAsync(string keyword)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/Tags/search?keyword={Uri.EscapeDataString(keyword)}");
            return await response.ReadAsAsync<List<TagVM>>();
        }

        // System Accounts
        public async Task<List<SystemAccountVM>> GetSystemAccountsAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/SystemAccounts");
            return await response.ReadAsAsync<List<SystemAccountVM>>();
        }

        public async Task<SystemAccountVM?> GetSystemAccountAsync(short id)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/SystemAccounts/{id}");
            return await response.ReadAsAsync<SystemAccountVM>();
        }

        public async Task<SystemAccountVM?> CreateSystemAccountAsync(CreateSystemAccountDTO createAccountDTO)
        {
            var json = JsonSerializer.Serialize(createAccountDTO);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/SystemAccounts", content);
            return await response.ReadAsAsync<SystemAccountVM>();
        }

        public async Task<bool> UpdateSystemAccountAsync(short id, UpdateSystemAccountDTO updateAccountDTO)
        {
            var json = JsonSerializer.Serialize(updateAccountDTO);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/SystemAccounts/{id}", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteSystemAccountAsync(short id)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/SystemAccounts/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<SystemAccountVM>> SearchSystemAccountsAsync(string keyword)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/SystemAccounts/search?keyword={Uri.EscapeDataString(keyword)}");
            return await response.ReadAsAsync<List<SystemAccountVM>>();
        }

        public async Task<LoginResponseDTO?> LoginAsync(LoginDTO loginDTO)
        {
            try
            {
                var url = $"{_baseUrl}/SystemAccounts/login";
                Console.WriteLine($"Login API Request: {url}");
                
                var json = JsonSerializer.Serialize(loginDTO);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync(url, content);
                Console.WriteLine($"Login API Response Status: {response.StatusCode}");
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Login API Error: {errorContent}");
                    return null;
                }
                
                return await response.ReadAsAsync<LoginResponseDTO>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Login API Exception: {ex.Message}");
                return null;
            }
        }
    }
}
