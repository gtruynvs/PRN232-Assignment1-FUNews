using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FUNews.RpWeb.Models;
using FUNews.RpWeb.Services;

namespace FUNews.RpWeb.Pages.Categories
{
    [CookieAuthentication(Roles = "Admin,Staff")]
    public class EditModel : PageModel
    {
        private readonly ApiClient _apiClient;

        public EditModel(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [BindProperty]
        public short Id { get; set; }

        [BindProperty]
        public UpdateCategoryDTO UpdateCategoryDTO { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(short id)
        {
            try
            {
                var category = await _apiClient.GetCategoryAsync(id);
                if (category == null)
                {
                    TempData["Error"] = "Category not found.";
                    return RedirectToPage("Index");
                }

                Id = category.CategoryId;
                UpdateCategoryDTO.CategoryName = category.CategoryName;
                UpdateCategoryDTO.CategoryDesciption = category.CategoryDesciption;
                UpdateCategoryDTO.IsActive = category.IsActive == true;
                return Page();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading category: " + ex.Message;
                return RedirectToPage("Index");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var ok = await _apiClient.UpdateCategoryAsync(Id, UpdateCategoryDTO);
                if (ok)
                {
                    TempData["Success"] = "Category updated.";
                    return RedirectToPage("Index");
                }
                TempData["Error"] = "Failed to update category.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error updating category: " + ex.Message;
            }
            return Page();
        }
    }
}


