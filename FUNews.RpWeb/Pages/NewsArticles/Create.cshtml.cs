using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.NewsArticles
{
    [CookieAuthentication(Roles = "Admin,Staff")]
    public class CreateModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly CookieAuthenticationService _cookieAuth;

        public CreateModel(ApiClient apiClient, CookieAuthenticationService cookieAuth)
        {
            _apiClient = apiClient;
            _cookieAuth = cookieAuth;
        }

        [BindProperty]
        public CreateNewsDTO CreateNewsDTO { get; set; } = new();

        [BindProperty]
        public List<CategoryVM> Categories { get; set; } = new();

        [BindProperty]
        public List<TagVM> Tags { get; set; } = new();

        public async Task OnGetAsync()
        {
            try
            {
                Categories = await _apiClient.GetCategoriesAsync();
                Tags = await _apiClient.GetTagsAsync();
                
                Console.WriteLine($"Create OnGet - Categories loaded: {Categories.Count}");
                foreach (var category in Categories)
                {
                    Console.WriteLine($"  - Category: {category.CategoryId} - {category.CategoryName}");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading form data: " + ex.Message;
                Categories = new List<CategoryVM>();
                Tags = new List<TagVM>();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Console.WriteLine($"Create OnPost - NewsArticleId: {CreateNewsDTO.NewsArticleId}");
            Console.WriteLine($"Create OnPost - ModelState.IsValid: {ModelState.IsValid}");
            
            if (!ModelState.IsValid)
            {
                Console.WriteLine("ModelState is invalid:");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"  - {error.ErrorMessage}");
                }
                await LoadFormDataAsync();
                return Page();
            }

            try
            {
                // Get current user ID from cookie
                var userId = _cookieAuth.GetUserId(HttpContext);
                if (!string.IsNullOrEmpty(userId) && short.TryParse(userId, out short userIdShort))
                {
                    CreateNewsDTO.CreatedById = userIdShort;
                }

                Console.WriteLine($"About to create article with data:");
                Console.WriteLine($"  - NewsArticleId: {CreateNewsDTO.NewsArticleId}");
                Console.WriteLine($"  - NewsTitle: {CreateNewsDTO.NewsTitle}");
                Console.WriteLine($"  - Headline: {CreateNewsDTO.Headline}");
                Console.WriteLine($"  - CategoryId: {CreateNewsDTO.CategoryId}");
                Console.WriteLine($"  - CreatedById: {CreateNewsDTO.CreatedById}");
                
                var createdArticle = await _apiClient.CreateNewsArticleAsync(CreateNewsDTO);

                if (createdArticle != null)
                {
                    TempData["Success"] = "News article created successfully!";
                    return RedirectToPage("Index");
                }
                else
                {
                    TempData["Error"] = "Failed to create news article. Please try again.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error creating news article: " + ex.Message;
            }

            await LoadFormDataAsync();
            return Page();
        }

        private async Task LoadFormDataAsync()
        {
            try
            {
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
