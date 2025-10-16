using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.NewsArticles
{
    [CookieAuthentication(Roles = "Admin,Staff")]
    public class DeleteModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly CookieAuthenticationService _cookieAuth;

        public DeleteModel(ApiClient apiClient, CookieAuthenticationService cookieAuth)
        {
            _apiClient = apiClient;
            _cookieAuth = cookieAuth;
        }

        [BindProperty]
        public NewsArticleVM? NewsArticle { get; set; }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                NewsArticle = await _apiClient.GetNewsArticleAsync(id);
                if (NewsArticle == null)
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading news article: " + ex.Message;
                return RedirectToPage("Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                // Enforce ownership unless admin
                var existing = await _apiClient.GetNewsArticleAsync(id);
                if (existing == null)
                {
                    TempData["Error"] = "Article not found.";
                    return RedirectToPage("Index");
                }
                var role = _cookieAuth.GetUserRole(HttpContext);
                if (!string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    var userIdStr = _cookieAuth.GetUserId(HttpContext);
                    if (string.IsNullOrEmpty(userIdStr) || !short.TryParse(userIdStr, out var userIdShort) || existing.CreatedById != userIdShort)
                    {
                        TempData["Error"] = "You can only delete your own articles.";
                        return RedirectToPage("Index");
                    }
                }

                var success = await _apiClient.DeleteNewsArticleAsync(id);

                if (success)
                {
                    TempData["Success"] = "News article deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Failed to delete news article. Please try again.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error deleting news article: " + ex.Message;
            }

            return RedirectToPage("Index");
        }
    }
}
