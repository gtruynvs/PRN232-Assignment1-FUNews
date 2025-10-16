using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.SystemAccounts
{
    [CookieAuthentication(Roles = "Admin,Staff")]
    public class IndexModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly ViewAuthenticationService _authService;
        private readonly CookieAuthenticationService _cookieAuth;

        public IndexModel(ApiClient apiClient, ViewAuthenticationService authService, CookieAuthenticationService cookieAuth)
        {
            _apiClient = apiClient;
            _authService = authService;
            _cookieAuth = cookieAuth;
        }

        [BindProperty]
        public List<SystemAccountVM> SystemAccounts { get; set; } = new();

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

        public ViewAuthenticationService AuthService => _authService;
        public string? CurrentUserId { get; private set; }

        public async Task OnGetAsync(string? searchTerm, string? sortBy, string? sortOrder, int page = 1)
        {
            CurrentPage = page;
            SearchTerm = searchTerm ?? string.Empty;
            SortBy = sortBy ?? "Id";
            SortOrder = sortOrder ?? "asc";

            try
            {
                CurrentUserId = _cookieAuth.GetUserId(HttpContext);
                // Load system accounts
                if (!string.IsNullOrEmpty(SearchTerm))
                {
                    SystemAccounts = await _apiClient.SearchSystemAccountsAsync(SearchTerm);
                }
                else
                {
                    SystemAccounts = await _apiClient.GetSystemAccountsAsync();
                }

                // Apply sorting
                SystemAccounts = SortBy switch
                {
                    "Id" => SortOrder == "asc" 
                        ? SystemAccounts.OrderBy(a => a.AccountId).ToList()
                        : SystemAccounts.OrderByDescending(a => a.AccountId).ToList(),
                    "Name" => SortOrder == "asc"
                        ? SystemAccounts.OrderBy(a => a.AccountName ?? "").ToList()
                        : SystemAccounts.OrderByDescending(a => a.AccountName ?? "").ToList(),
                    _ => SystemAccounts.OrderBy(a => a.AccountId).ToList()
                };

                // Apply pagination
                TotalPages = (int)Math.Ceiling((double)SystemAccounts.Count / PageSize);
                SystemAccounts = SystemAccounts.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading system accounts: " + ex.Message;
                SystemAccounts = new List<SystemAccountVM>();
            }
        }

        // Ban/Unban handlers removed per requirement: Admin only views users
    }
}
