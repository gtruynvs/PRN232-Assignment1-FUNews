using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.Public
{
    public class IndexModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly CookieAuthenticationService _cookieAuth;

        public IndexModel(ApiClient apiClient, CookieAuthenticationService cookieAuth)
        {
            _apiClient = apiClient;
            _cookieAuth = cookieAuth;
        }

        [BindProperty]
        public List<NewsArticleVM> NewsArticles { get; set; } = new();

        [BindProperty]
        public string SearchTerm { get; set; } = string.Empty;

        [BindProperty]
        public int CurrentPage { get; set; } = 1;

        [BindProperty]
        public int TotalPages { get; set; } = 1;

        [BindProperty]
        public int PageSize { get; set; } = 12;

        public async Task OnGetAsync(string? searchTerm, int page = 1)
        {
            CurrentPage = page;
            SearchTerm = searchTerm ?? string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(SearchTerm))
                {
                    NewsArticles = await _apiClient.SearchNewsArticlesAsync(SearchTerm);
                }
                else
                {
                    NewsArticles = await _apiClient.GetActiveNewsArticlesAsync();
                }

                // Filter only active articles for public view
                NewsArticles = NewsArticles.Where(a => a.NewsStatus == true).ToList();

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

        public async Task<IActionResult> OnPostLoginAsync(string usernameOrEmail, string password)
        {
            try
            {
                var loginDTO = new LoginDTO
                {
                    UsernameOrEmail = usernameOrEmail,
                    Password = password
                };

                var response = await _apiClient.LoginAsync(loginDTO);

                if (response?.Success == true && response.Account != null)
                {
                    // Store user information in encrypted cookie
                    _cookieAuth.SetAuthenticationCookie(
                        HttpContext,
                        response.Account.AccountId.ToString(),
                        response.Account.AccountName ?? "",
                        response.Account.RoleName ?? "User"
                    );

                    TempData["Success"] = "Login successful!";
                    
                    // Redirect based on role
                    return response.Account.AccountRole switch
                    {
                        0 => RedirectToPage("/Admin/Dashboard"), // Admin
                        1 => RedirectToPage("/Staff/Dashboard"), // Staff
                        2 => RedirectToPage("/Public/Index"), // Lecturer (Guest)
                        _ => RedirectToPage("/Public/Index")
                    };
                }
                else
                {
                    TempData["Error"] = response?.Message ?? "Login failed. Please check your credentials.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Login error: " + ex.Message;
            }

            return Page();
        }
    }
}
