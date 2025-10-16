using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.Staff
{
    [CookieAuthentication(Roles = "Admin,Staff")]
    public class DashboardModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly CookieAuthenticationService _cookieAuth;

        public DashboardModel(ApiClient apiClient, CookieAuthenticationService cookieAuth)
        {
            _apiClient = apiClient;
            _cookieAuth = cookieAuth;
        }

        public int MyArticles { get; set; }
        public int ActiveArticles { get; set; }
        public int TotalCategories { get; set; }
        public int TotalTags { get; set; }
        public List<NewsArticleVM> MyRecentArticles { get; set; } = new();

        public async Task OnGetAsync()
        {
            try
            {
                var userId = _cookieAuth.GetUserId(HttpContext);
                if (!string.IsNullOrEmpty(userId) && short.TryParse(userId, out short userIdShort))
                {
                    var myArticles = await _apiClient.GetNewsArticlesByAuthorAsync(userIdShort);
                    MyArticles = myArticles.Count();
                    ActiveArticles = myArticles.Count(a => a.NewsStatus == true);
                    MyRecentArticles = myArticles.OrderByDescending(a => a.CreatedDate).Take(10).ToList();
                }

                var categories = await _apiClient.GetCategoriesAsync();
                TotalCategories = categories.Count;

                var tags = await _apiClient.GetTagsAsync();
                TotalTags = tags.Count;
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading dashboard data: " + ex.Message;
            }
        }
    }
}
