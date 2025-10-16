using FUNewsManagementWeb.Models;
using Newtonsoft.Json;
using System.Text;

namespace FUNewsManagementWeb.Services
{
    public class NewsService
    {
        private readonly ApiService _apiService;

        public NewsService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<List<NewsArticleViewModel>?> GetActiveNewsAsync()
        {
            return await _apiService.GetListAsync<NewsArticleViewModel>("/api/newsarticles/active");
        }

        public async Task<List<NewsArticleViewModel>?> GetAllNewsAsync(bool includeInactive = false)
        {
            var endpoint = includeInactive ? "/api/newsarticles?includeInactive=true" : "/api/newsarticles";
            return await _apiService.GetListAsync<NewsArticleViewModel>(endpoint);
        }

        public async Task<NewsArticleViewModel?> GetNewsByIdAsync(string id)
        {
            return await _apiService.GetAsync<NewsArticleViewModel>($"/api/newsarticles/{id}");
        }

        public async Task<bool> CreateNewsAsync(CreateNewsArticleViewModel news)
        {
            var result = await _apiService.PostAsync<object>("/api/newsarticles", news);
            return result != null;
        }

        public async Task<bool> UpdateNewsAsync(string id, UpdateNewsArticleViewModel news)
        {
            return await _apiService.PutAsync($"/api/newsarticles/{id}", news);
        }

        public async Task<bool> DeleteNewsAsync(string id)
        {
            return await _apiService.DeleteAsync($"/api/newsarticles/{id}");
        }

        public async Task<List<NewsArticleViewModel>?> SearchNewsAsync(string keyword)
        {
            return await _apiService.GetListAsync<NewsArticleViewModel>($"/api/newsarticles/search?keyword={Uri.EscapeDataString(keyword)}");
        }

        public async Task<List<NewsArticleViewModel>?> GetNewsByAuthorAsync(short authorId)
        {
            return await _apiService.GetListAsync<NewsArticleViewModel>($"/api/newsarticles/author/{authorId}");
        }

        public async Task<List<NewsArticleViewModel>?> GetNewsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var startDateStr = startDate.ToString("yyyy-MM-dd");
            var endDateStr = endDate.ToString("yyyy-MM-dd");
            return await _apiService.GetListAsync<NewsArticleViewModel>($"/api/newsarticles/date-range?startDate={startDateStr}&endDate={endDateStr}");
        }
    }
}
