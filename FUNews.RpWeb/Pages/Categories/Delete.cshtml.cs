using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.Categories
{
    [CookieAuthentication(Roles = "Admin,Staff")]
    public class DeleteModel : PageModel
    {
        private readonly ApiClient _apiClient;

        public DeleteModel(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [BindProperty]
        public short Id { get; set; }

        public async Task<IActionResult> OnGetAsync(short id)
        {
            Id = id;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                var ok = await _apiClient.DeleteCategoryAsync(Id);
                if (ok)
                {
                    TempData["Success"] = "Category deleted.";
                    return RedirectToPage("Index");
                }
                TempData["Error"] = "Failed to delete category.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error deleting category: " + ex.Message;
            }
            return Page();
        }
    }
}


