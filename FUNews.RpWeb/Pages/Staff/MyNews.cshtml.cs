using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.Staff
{
    [CookieAuthentication(Roles = "Admin,Staff")]
    public class MyNewsModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly CookieAuthenticationService _cookieAuth;

        public MyNewsModel(ApiClient apiClient, CookieAuthenticationService cookieAuth)
        {
            _apiClient = apiClient;
            _cookieAuth = cookieAuth;
        }

        public List<NewsArticleVM> Articles { get; set; } = new();

        public async Task OnGetAsync()
        {
            var userIdStr = _cookieAuth.GetUserId(HttpContext);
            if (short.TryParse(userIdStr, out var userId))
            {
                Articles = await _apiClient.GetNewsArticlesByAuthorAsync(userId);
                Articles = Articles.OrderByDescending(a => a.CreatedDate).ToList();
            }
            else
            {
                Articles = new List<NewsArticleVM>();
            }
        }
    }
}


