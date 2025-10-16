using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.Categories
{
    [CookieAuthentication(Roles = "Admin,Staff")]
    public class CreateModel : PageModel
    {
        private readonly ApiClient _apiClient;

        public CreateModel(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [BindProperty]
        public CreateCategoryDTO CreateCategoryDTO { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            // Set default values
            CreateCategoryDTO.IsActive = true;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var createdCategory = await _apiClient.CreateCategoryAsync(CreateCategoryDTO);

                    if (createdCategory != null)
                    {
                        TempData["Success"] = "Category created successfully!";
                        return RedirectToPage("Index");
                    }
                    else
                    {
                        TempData["Error"] = "Failed to create category. Please try again.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Error creating category: " + ex.Message;
                }
            }

            return Page();
        }
    }
}
