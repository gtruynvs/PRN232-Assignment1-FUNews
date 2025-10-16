using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.Categories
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
                // Load categories
                if (!string.IsNullOrEmpty(SearchTerm))
                {
                    Categories = await _apiClient.SearchCategoriesAsync(SearchTerm);
                }
                else
                {
                    Categories = await _apiClient.GetCategoriesAsync();
                }

                // Apply sorting
                Categories = SortBy switch
                {
                    "Id" => SortOrder == "asc" 
                        ? Categories.OrderBy(c => c.CategoryId).ToList()
                        : Categories.OrderByDescending(c => c.CategoryId).ToList(),
                    "Name" => SortOrder == "asc"
                        ? Categories.OrderBy(c => c.CategoryName ?? "").ToList()
                        : Categories.OrderByDescending(c => c.CategoryName ?? "").ToList(),
                    _ => Categories.OrderBy(c => c.CategoryId).ToList()
                };

                // Apply pagination
                TotalPages = (int)Math.Ceiling((double)Categories.Count / PageSize);
                Categories = Categories.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading categories: " + ex.Message;
                Categories = new List<CategoryVM>();
            }
        }
    }
}
