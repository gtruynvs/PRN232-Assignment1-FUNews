using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.Categories
{
    [CookieAuthentication(Roles = "Admin,Staff")]
    public class DetailsModel : PageModel
    {
        private readonly ApiClient _apiClient;

        public DetailsModel(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public CategoryVM? Category { get; set; }

        public async Task OnGetAsync(short id)
        {
            try
            {
                Category = await _apiClient.GetCategoryAsync(id);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading category: " + ex.Message;
            }
        }
    }
}


