using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.NewsArticles
{
    [CookieAuthentication(Roles = "Admin,Staff")]
    public class IndexModel : PageModel
    {
        private readonly ApiClient _apiClient;

        public IndexModel(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [BindProperty]
        public List<NewsArticleVM> NewsArticles { get; set; } = new();

        [BindProperty]
        public List<CategoryVM> Categories { get; set; } = new();

        [BindProperty]
        public string SearchTerm { get; set; } = string.Empty;

        [BindProperty]
        public string SortBy { get; set; } = "Id";

        [BindProperty]
        public string SortOrder { get; set; } = "asc";

        [BindProperty]
        public int CurrentPage { get; set; } = 1;

        [BindProperty]
        public int TotalPages { get; set; } = 1;

        [BindProperty]
        public int PageSize { get; set; } = 10;

        public async Task OnGetAsync(string? searchTerm, string? sortBy, string? sortOrder, int page = 1)
        {
            CurrentPage = page;
            SearchTerm = searchTerm ?? string.Empty;
            SortBy = sortBy ?? "Id";
            SortOrder = sortOrder ?? "asc";

            try
            {
                // Load news articles
                if (!string.IsNullOrEmpty(SearchTerm))
                {
                    NewsArticles = await _apiClient.SearchNewsArticlesAsync(SearchTerm);
                }
                else
                {
                    NewsArticles = await _apiClient.GetNewsArticlesAsync(true); // Include inactive
                }

                // Apply sorting
                NewsArticles = SortBy switch
                {
                    "Id" => SortOrder == "asc" 
                        ? NewsArticles.OrderBy(a => a.NewsArticleId).ToList()
                        : NewsArticles.OrderByDescending(a => a.NewsArticleId).ToList(),
                    "Name" => SortOrder == "asc"
                        ? NewsArticles.OrderBy(a => a.NewsTitle ?? "").ToList()
                        : NewsArticles.OrderByDescending(a => a.NewsTitle ?? "").ToList(),
                    _ => NewsArticles.OrderBy(a => a.NewsArticleId).ToList()
                };

                // Apply pagination
                TotalPages = (int)Math.Ceiling((double)NewsArticles.Count / PageSize);
                NewsArticles = NewsArticles.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading news articles: " + ex.Message;
                NewsArticles = new List<NewsArticleVM>();
            }
        }
    }
}
