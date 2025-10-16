using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.Admin
{
    [CookieAuthentication(Roles = "Admin")]
    public class DashboardModel : PageModel
    {
        private readonly ApiClient _apiClient;

        public DashboardModel(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public int TotalNewsArticles { get; set; }
        public int ActiveNewsArticles { get; set; }
        public int TotalAccounts { get; set; }
        public int TotalCategories { get; set; }
        public List<NewsArticleVM> RecentArticles { get; set; } = new();
        public DateTime SelectedDate { get; set; }
        public int SelectedDayCount { get; set; }
        public int SelectedMonthCount { get; set; }

        public async Task OnGetAsync(DateTime? selectedDate)
        {
            try
            {
                SelectedDate = selectedDate?.Date ?? DateTime.Today;
                var allArticles = await _apiClient.GetNewsArticlesAsync(true);
                TotalNewsArticles = allArticles.Count;
                ActiveNewsArticles = allArticles.Count(a => a.NewsStatus == true);
                RecentArticles = allArticles.OrderByDescending(a => a.CreatedDate).Take(10).ToList();

                // Counts for selected day and month
                SelectedDayCount = allArticles.Count(a => a.CreatedDate.HasValue && a.CreatedDate.Value.Date == SelectedDate);
                SelectedMonthCount = allArticles.Count(a => a.CreatedDate.HasValue && a.CreatedDate.Value.Year == SelectedDate.Year && a.CreatedDate.Value.Month == SelectedDate.Month);

                var accounts = await _apiClient.GetSystemAccountsAsync();
                TotalAccounts = accounts.Count;

                var categories = await _apiClient.GetCategoriesAsync();
                TotalCategories = categories.Count;
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading dashboard data: " + ex.Message;
            }
        }
    }
}
