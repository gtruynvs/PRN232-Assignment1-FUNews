using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.NewsArticles
{
    [CookieAuthentication(Roles = "Admin,Staff")]
    public class DetailsModel : PageModel
    {
        private readonly ApiClient _apiClient;

        public DetailsModel(ApiClient apiClient)
        {
            _apiClient = apiClient;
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
    }
}
