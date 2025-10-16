using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.NewsArticles
{
    [CookieAuthentication(Roles = "Admin,Staff")]
    public class EditModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly CookieAuthenticationService _cookieAuth;

        public EditModel(ApiClient apiClient, CookieAuthenticationService cookieAuth)
        {
            _apiClient = apiClient;
            _cookieAuth = cookieAuth;
        }

        [BindProperty]
        public UpdateNewsDTO UpdateNewsDTO { get; set; } = new();

        [BindProperty]
        public NewsArticleVM? NewsArticle { get; set; }

        [BindProperty]
        public List<CategoryVM> Categories { get; set; } = new();

        [BindProperty]
        public List<TagVM> Tags { get; set; } = new();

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

                // Enforce ownership: staff can only edit own articles; admin bypasses
                var currentUserIdStr = _cookieAuth.GetUserId(HttpContext);
                var currentRole = _cookieAuth.GetUserRole(HttpContext);
                if (string.Equals(currentRole, "Staff", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrEmpty(currentUserIdStr) || !short.TryParse(currentUserIdStr, out var currentUserId) || NewsArticle.CreatedById != currentUserId)
                    {
                        TempData["Error"] = "You can only edit your own articles.";
                        return RedirectToPage("Index");
                    }
                }

                // Populate UpdateNewsDTO with current values
                UpdateNewsDTO.NewsArticleId = NewsArticle.NewsArticleId;
                UpdateNewsDTO.NewsTitle = NewsArticle.NewsTitle;
                UpdateNewsDTO.Headline = NewsArticle.Headline;
                UpdateNewsDTO.NewsContent = NewsArticle.NewsContent;
                UpdateNewsDTO.NewsSource = NewsArticle.NewsSource;
                UpdateNewsDTO.CategoryId = NewsArticle.CategoryId;
                UpdateNewsDTO.NewsStatus = NewsArticle.NewsStatus;
                
                Console.WriteLine($"Edit OnGet - NewsArticleId: {NewsArticle.NewsArticleId}");
                Console.WriteLine($"Edit OnGet - NewsArticle.Headline: {NewsArticle.Headline}");
                Console.WriteLine($"Edit OnGet - UpdateNewsDTO.NewsArticleId: {UpdateNewsDTO.NewsArticleId}");
                Console.WriteLine($"Edit OnGet - UpdateNewsDTO.Headline: {UpdateNewsDTO.Headline}");

                Categories = await _apiClient.GetCategoriesAsync();
                Tags = await _apiClient.GetTagsAsync();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading news article: " + ex.Message;
                return RedirectToPage("Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Console.WriteLine($"Edit OnPost - NewsArticleId: {UpdateNewsDTO.NewsArticleId}");
            Console.WriteLine($"Edit OnPost - Headline: {UpdateNewsDTO.Headline}");
            Console.WriteLine($"Edit OnPost - NewsTitle: {UpdateNewsDTO.NewsTitle}");
            Console.WriteLine($"Edit OnPost - ModelState.IsValid: {ModelState.IsValid}");
            
            // Check if NewsArticleId is provided
            if (string.IsNullOrEmpty(UpdateNewsDTO.NewsArticleId))
            {
                Console.WriteLine("ERROR: NewsArticleId is null or empty!");
                TempData["Error"] = "Invalid article ID. Please try again.";
                await LoadFormDataAsync();
                return Page();
            }
            
            // Temporarily skip ModelState validation to test API call
            // if (!ModelState.IsValid)
            // {
            //     Console.WriteLine("ModelState is invalid:");
            //     foreach (var key in ModelState.Keys)
            //     {
            //         var entry = ModelState[key];
            //         if (entry.Errors.Any())
            //         {
            //             Console.WriteLine($"  - {key}: {string.Join(", ", entry.Errors.Select(e => e.ErrorMessage))}");
            //         }
            //     }
            //     await LoadFormDataAsync();
            //     return Page();
            // }

            try
            {
                // Enforce ownership again on post
                var userId = _cookieAuth.GetUserId(HttpContext);
                var role = _cookieAuth.GetUserRole(HttpContext);
                if (!string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    // Non-admin must own the article
                    var existing = await _apiClient.GetNewsArticleAsync(UpdateNewsDTO.NewsArticleId);
                    if (existing == null)
                    {
                        TempData["Error"] = "Article not found.";
                        await LoadFormDataAsync();
                        return Page();
                    }
                    if (string.IsNullOrEmpty(userId) || !short.TryParse(userId, out var currentUserId) || existing.CreatedById != currentUserId)
                    {
                        TempData["Error"] = "You can only edit your own articles.";
                        return RedirectToPage("Index");
                    }
                }
                if (!string.IsNullOrEmpty(userId) && short.TryParse(userId, out short userIdShort))
                {
                    UpdateNewsDTO.UpdatedById = userIdShort;
                }

                Console.WriteLine($"About to update article {UpdateNewsDTO.NewsArticleId}");
                var success = await _apiClient.UpdateNewsArticleAsync(UpdateNewsDTO.NewsArticleId, UpdateNewsDTO);

                if (success)
                {
                    TempData["Success"] = "News article updated successfully!";
                    return RedirectToPage("Index");
                }
                else
                {
                    TempData["Error"] = "Failed to update news article. Please try again.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error updating news article: " + ex.Message;
            }

            await LoadFormDataAsync();
            return Page();
        }

        private async Task LoadFormDataAsync()
        {
            try
            {
                if (!string.IsNullOrEmpty(UpdateNewsDTO.NewsArticleId))
                {
                    NewsArticle = await _apiClient.GetNewsArticleAsync(UpdateNewsDTO.NewsArticleId);
                }
                Categories = await _apiClient.GetCategoriesAsync();
                Tags = await _apiClient.GetTagsAsync();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading form data: " + ex.Message;
                Categories = new List<CategoryVM>();
                Tags = new List<TagVM>();
            }
        }
    }
}
